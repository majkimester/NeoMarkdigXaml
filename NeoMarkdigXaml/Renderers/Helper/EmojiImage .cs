using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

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

			if (drawing != null)
			{
				Stretch = Stretch.Uniform;
				Source = drawing;
				Width = drawing.Width;                       // = natural size of the drawing
				Height = drawing.Height;
				Margin = new Thickness(0, 0, 0, -overhang * FontSize);   // only the overhang, works in WPF
				return;
			}

			// Falback version with monochrom bitmap renderer
			Source = CreateEmojiImage(Emoji, FontFamily, FontSize, VisualTreeHelper.GetDpi(this).PixelsPerDip);
			Width = Source.Width;
			Height = Source.Height;
		}

		private BitmapSource CreateEmojiImage(string emoji, FontFamily fontFamily, double size, double pixelsPerDip)
		{
			var text = new FormattedText(
				emoji,
				CultureInfo.InvariantCulture,
				FlowDirection.LeftToRight,
				new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
				size,
				Brushes.Black,
				pixelsPerDip);

			var dpi = 96.0 * pixelsPerDip;
			var width = Math.Max(1, (int)Math.Ceiling(text.WidthIncludingTrailingWhitespace * pixelsPerDip));
			var height = Math.Max(1, (int)Math.Ceiling(text.Height * pixelsPerDip));

			var visual = new DrawingVisual();
			using (var dc = visual.RenderOpen())
			{
				dc.DrawText(text, new Point(0, 0));
			}

			var bmp = new RenderTargetBitmap(width, height, dpi, dpi, PixelFormats.Pbgra32);
			bmp.Render(visual);
			bmp.Freeze();

			return bmp;
		}
	}
}
