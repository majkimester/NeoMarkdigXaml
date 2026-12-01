using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Neo.Markdig.Xaml
{
	public class EmojiImage : Image
	{
		public static readonly DependencyProperty EmojiProperty =
			DependencyProperty.Register(nameof(Emoji), typeof(string), typeof(EmojiImage), new PropertyMetadata(null, OnChanged));

		public static readonly DependencyProperty FontFamilyProperty =
			TextElement.FontFamilyProperty.AddOwner(typeof(EmojiImage),	new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily, FrameworkPropertyMetadataOptions.Inherits, OnChanged));

		public static readonly DependencyProperty FontSizeProperty =
			TextElement.FontSizeProperty.AddOwner(typeof(EmojiImage), new FrameworkPropertyMetadata(SystemFonts.MessageFontSize, FrameworkPropertyMetadataOptions.Inherits, OnChanged));

		public EmojiImage()
		{
			Stretch = Stretch.None;
			StretchDirection = StretchDirection.DownOnly;
		}

		public string Emoji 
		{ 
			get => (string)GetValue(EmojiProperty); 
			set => SetValue(EmojiProperty, value); 
		}

		public FontFamily FontFamily 
		{ 
			get => (FontFamily)GetValue(FontFamilyProperty); 
			set => SetValue(FontFamilyProperty, value); 
		}

		public double FontSize 
		{ 
			get => (double)GetValue(FontSizeProperty); 
			set => SetValue(FontSizeProperty, value);
		}

		private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
			=> ((EmojiImage)d).Update();

		private void Update()
		{
			if (String.IsNullOrEmpty(Emoji) || FontFamily == null || FontSize <= 0)
			{
				Source = null;
				return;
			}

			// Try rendering vector version with color font
			var cp = Char.ConvertToUtf32(Emoji, 0);              // 'fe0f' and other trailing parts are ignored
			var font = ColorFont.Get(FontFamily);
			double overhang = 0.0;
			var drawing = font?.Create(cp, Brushes.Black, FontSize, out overhang);
			if (drawing == null)
			{
				// Create BW vector fallback
				drawing = CreateFallback(Emoji, FontFamily, Brushes.Black, FontSize, out overhang);
			}

			if (drawing != null)
			{
				Stretch = Stretch.Uniform;
				Source = drawing;
				Width = drawing.Width;                       // = natural size of the drawing
				Height = drawing.Height;
				Margin = new Thickness(0, 0, 0, -overhang * FontSize);   // only the overhang, works in WPF
			}
		}

		public static DrawingImage CreateFallback(string emoji, FontFamily family, Brush foreground, double em, out double overhang)
		{
			var text = new FormattedText(
				emoji,
				CultureInfo.InvariantCulture,
				FlowDirection.LeftToRight,
				new Typeface(family, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
				em,
				foreground,
				1.0);

			var geometry = text.BuildGeometry(new Point(0, 0));

			var width = text.WidthIncludingTrailingWhitespace;
			var baseline = text.Baseline;
			var ink = geometry.IsEmpty() ? Rect.Empty : geometry.Bounds;
			var bottom = ink.IsEmpty ? baseline : Math.Max(baseline, ink.Bottom);

			overhang = (bottom - baseline) / em;

			var bounds = new Rect(0, 0, width, bottom);

			var group = new DrawingGroup();
			group.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(bounds)));
			if (!geometry.IsEmpty())
				group.Children.Add(new GeometryDrawing(foreground, null, geometry));
			group.ClipGeometry = new RectangleGeometry(bounds);
			group.Freeze();

			var image = new DrawingImage(group);
			image.Freeze();
			return image;
		}
	}
}
