using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Neo.Markdig.Xaml
{
	public sealed class ColorFont
	{
		private const double Em = 100;   // build at a fixed size, let Image scale it
		private readonly Dictionary<ushort, (int First, int Count)> bases = new Dictionary<ushort, (int, int)>();
		private readonly List<(ushort Glyph, ushort Palette)> layers = new List<(ushort, ushort)>();
		private Color[] palette = new Color[0];

		public GlyphTypeface Glyphs { get; }

		private ColorFont(GlyphTypeface glyphs) { Glyphs = glyphs; }

		private static readonly Dictionary<string, ColorFont> cache = new Dictionary<string, ColorFont>();

		public static ColorFont Get(FontFamily family)
		{
			var key = family.Source;
			if (cache.TryGetValue(key, out var cf))
				return cf;

			cf = null;
			var typeface = new Typeface(family, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
			if (typeface.TryGetGlyphTypeface(out var gt))
			{
				cf = new ColorFont(gt);
				try { cf.Load(File.ReadAllBytes(gt.FontUri.LocalPath)); }
				catch { /* unreadable: still usable as monochrome */ }
			}
			cache[key] = cf;
			return cf;
		}

		// --- parsing (all font data is big endian) ---
		private static int U16(byte[] d, int o) => (d[o] << 8) | d[o + 1];
		private static int U32(byte[] d, int o) => (d[o] << 24) | (d[o + 1] << 16) | (d[o + 2] << 8) | d[o + 3];

		private static bool FindTable(byte[] d, string tag, out int offset)
		{
			offset = 0;
			if (d.Length < 12 || d[0] == 't' && d[1] == 't' && d[2] == 'c' && d[3] == 'f')
				return false;                       // .ttc collections are not handled here
			var n = U16(d, 4);
			for (var i = 0; i < n; i++)
			{
				var r = 12 + i * 16;
				if (Encoding.ASCII.GetString(d, r, 4) == tag)
				{
					offset = U32(d, r + 8);
					return true;
				}
			}
			return false;
		}

		private void Load(byte[] d)
		{
			if (!FindTable(d, "COLR", out var colr) || !FindTable(d, "CPAL", out var cpal))
				return;                             // e.g. Win7: no color tables, monochrome only

			// CPAL: use palette 0
			var numRecords = U16(d, cpal + 6);
			var colorsOff = cpal + U32(d, cpal + 8);
			var firstColor = U16(d, cpal + 12);
			palette = new Color[numRecords];
			for (var i = 0; i < numRecords; i++)
			{
				var o = colorsOff + (firstColor + i) * 4;   // B, G, R, A
				palette[i] = Color.FromArgb(d[o + 3], d[o + 2], d[o + 1], d[o]);
			}

			// COLR version 0
			var numBase = U16(d, colr + 2);
			var baseOff = colr + U32(d, colr + 4);
			var layerOff = colr + U32(d, colr + 8);
			var numLayers = U16(d, colr + 12);

			for (var i = 0; i < numBase; i++)
			{
				var o = baseOff + i * 6;
				bases[(ushort)U16(d, o)] = (U16(d, o + 2), U16(d, o + 4));
			}
			for (var i = 0; i < numLayers; i++)
			{
				var o = layerOff + i * 4;
				layers.Add(((ushort)U16(d, o), (ushort)U16(d, o + 2)));
			}
		}

		// --- drawing ---
		private Geometry Outline(ushort glyph)
		{
			var run = new GlyphRun(Glyphs, 0, false, Em, 1.0f,
				new[] { glyph }, new Point(0, Glyphs.Baseline * Em),
				new[] { Glyphs.AdvanceWidths[glyph] * Em },
				null, null, null, null, null, null);
			return run.BuildGeometry();
		}

		/// <summary>Em-relative metrics: width, height and descent, to size the Image from FontSize.</summary>
		public void GetMetrics(int codePoint, out double width, out double height, out double descent)
		{
			Glyphs.CharacterToGlyphMap.TryGetValue(codePoint, out var gi);
			width = Glyphs.AdvanceWidths[gi];
			height = Glyphs.Height;
			descent = Glyphs.Height - Glyphs.Baseline;
		}

		public DrawingImage Create(int codePoint, Brush foreground)
		{
			if (!Glyphs.CharacterToGlyphMap.TryGetValue(codePoint, out var gi))
				return null;

			var group = new DrawingGroup();
			// transparent rectangle fixes the bounds, so every emoji has the same box
			group.Children.Add(new GeometryDrawing(Brushes.Transparent, null,
				new RectangleGeometry(new Rect(0, 0, Glyphs.AdvanceWidths[gi] * Em, Glyphs.Height * Em))));

			if (bases.TryGetValue(gi, out var b))
			{
				for (var i = 0; i < b.Count; i++)
				{
					var (glyph, pal) = layers[b.First + i];
					var brush = pal == 0xFFFF ? foreground : new SolidColorBrush(palette[pal]);   // 0xFFFF = text color
					var geometry = Outline(glyph);
					if (!geometry.IsEmpty())
						group.Children.Add(new GeometryDrawing(brush, null, geometry));
				}
			}
			else
			{
				var geometry = Outline(gi);                 // no color layers: monochrome
				if (!geometry.IsEmpty())
					group.Children.Add(new GeometryDrawing(foreground, null, geometry));
			}

			group.Freeze();
			var image = new DrawingImage(group);
			image.Freeze();
			return image;
		}
	}
}
