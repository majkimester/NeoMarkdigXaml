#region -- copyright --
//
// Licensed to the Apache Software Foundation (ASF) under one
// or more contributor license agreements.  See the NOTICE file
// distributed with this work for additional information
// regarding copyright ownership.  The ASF licenses this file
// to you under the Apache License, Version 2.0 (the
// "License"); you may not use this file except in compliance
// with the License.  You may obtain a copy of the License at
// 
//   http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing,
// software distributed under the License is distributed on an
// "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
// KIND, either express or implied.  See the License for the
// specific language governing permissions and limitations
// under the License.
//
#endregion

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Markdig.Extensions.Emoji;

namespace Neo.Markdig.Xaml.Renderers.Extensions
{
	/// <summary> </summary>
	public class EmojiRenderer : XamlObjectRenderer<EmojiInline>
    {
		///// <summary></summary>
		///// <param name="renderer"></param>
		///// <param name="emoji"></param>
		protected override void Write(XamlMarkdownWriter renderer, EmojiInline emoji)
		{
			if (emoji.Content.IsEmpty)
				return;

			renderer.WriteStartObject(typeof(InlineUIContainer));
			renderer.WriteResourceMember(null, MarkdownXaml.EmojiStyleKey);
			renderer.WriteStartMember(nameof(InlineUIContainer.Child));

			renderer.WriteStartObject(typeof(EmojiImage));
			renderer.WriteMember(EmojiImage.EmojiProperty, emoji.Content.ToString());
			renderer.WriteMember(Image.VerticalAlignmentProperty, VerticalAlignment.Center);
			renderer.WriteEndObject();

			renderer.WriteEndMember();
			renderer.WriteEndObject();

			//BitmapSource emojiSource = CreateEmojiImage(emoji.Content.ToString(), 24);

			//renderer.WriteStartObject(typeof(InlineUIContainer));
			//renderer.WriteResourceMember(null, MarkdownXaml.EmojiStyleKey);
			//renderer.WriteStartMember(nameof(InlineUIContainer.Child));

			//renderer.WriteStartObject(typeof(Image));
			//renderer.WriteMember(Image.SourceProperty, emojiSource);
			//renderer.WriteMember(Image.WidthProperty, emojiSource.Width);
			//renderer.WriteMember(Image.HeightProperty, emojiSource.Height);
			//renderer.WriteMember(Image.VerticalAlignmentProperty, VerticalAlignment.Center);
			//renderer.WriteEndObject();

			//renderer.WriteEndMember();
			//renderer.WriteEndObject();
		} // proc Write

		//public static BitmapSource CreateEmojiImage(string emoji, double size)
		//{
		//	// 1. Create the text layout using Segoe UI Emoji
		//	FormattedText formattedText = new FormattedText(
		//		emoji,
		//		CultureInfo.InvariantCulture,
		//		FlowDirection.LeftToRight,
		//		new Typeface("Segoe UI Emoji"),
		//		size,
		//		Brushes.Black, // Fallback brush
		//		VisualTreeHelper.GetDpi(new Image()).PixelsPerDip
		//	);

		//	// 2. Determine sizing based on the rendered text
		//	int width = (int)Math.Ceiling(formattedText.Width);
		//	int height = (int)Math.Ceiling(formattedText.Height);

		//	// Prevent 0-pixel crashes for empty strings
		//	if (width <= 0) width = 1;
		//	if (height <= 0) height = 1;

		//	// 3. Render into a visual drawing layer
		//	DrawingVisual drawingVisual = new DrawingVisual();
		//	using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		//	{
		//		drawingContext.DrawText(formattedText, new Point(0, 0));
		//	}

		//	// 4. Convert the visual layer into a bitmap image
		//	RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(
		//		width, height, 96, 96, PixelFormats.Pbgra32
		//	);
		//	renderTargetBitmap.Render(drawingVisual);

		//	return renderTargetBitmap;
		//}

	} // class EmojiRenderer
}
