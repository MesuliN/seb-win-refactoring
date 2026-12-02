/*
 * Copyright (c) 2026 ETH Zürich, IT Services
 * 
 * This Source Code Form is subject to the terms of the Mozilla Public
 * License, v. 2.0. If a copy of the MPL was not distributed with this
 * file, You can obtain one at http://mozilla.org/MPL/2.0/.
 */

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SafeExamBrowser.UserInterface.Shared.Utilities;

namespace SafeExamBrowser.UserInterface.Shared
{
	/// <summary>
	/// Transparent, click-through overlay window that renders the MUT logo watermark over a host element
	/// (including Win32 child windows such as <see cref="System.Windows.Forms.Integration.WindowsFormsHost"/>).
	/// </summary>
	public class WatermarkWindow : Window
	{
		private readonly Window ownerWindow;
		private readonly FrameworkElement targetHost;

		public WatermarkWindow(Window owner, FrameworkElement targetHost, Uri imageUri)
		{
			this.ownerWindow = owner ?? throw new ArgumentNullException(nameof(owner));
			this.targetHost = targetHost ?? throw new ArgumentNullException(nameof(targetHost));

			AllowsTransparency = true;
			Background = Brushes.Transparent;
			Focusable = false;
			IsHitTestVisible = false;
			Owner = ownerWindow;
			ResizeMode = ResizeMode.NoResize;
			ShowActivated = false;
			ShowInTaskbar = false;
			WindowStyle = WindowStyle.None;

			var image = new Image
			{
				HorizontalAlignment = HorizontalAlignment.Center,
				IsHitTestVisible = false,
				MaxHeight = 240,
				MaxWidth = 420,
				Opacity = 0.08,
				Source = new BitmapImage(imageUri),
				Stretch = Stretch.Uniform,
				VerticalAlignment = VerticalAlignment.Center
			};

			var container = new Grid { IsHitTestVisible = false };
			container.Children.Add(image);
			Content = container;

			SourceInitialized += (o, e) => this.MakeClickThrough();
			ownerWindow.Closed += OwnerWindow_Closed;
			ownerWindow.IsVisibleChanged += OwnerLayoutChanged;
			ownerWindow.Loaded += OwnerLayoutChanged;
			ownerWindow.LocationChanged += OwnerLayoutChanged;
			ownerWindow.SizeChanged += OwnerLayoutChanged;
			ownerWindow.StateChanged += OwnerLayoutChanged;
			targetHost.IsVisibleChanged += OwnerLayoutChanged;
			targetHost.SizeChanged += OwnerLayoutChanged;
		}

		private void OwnerLayoutChanged(object sender, EventArgs e)
		{
			UpdateBounds();
		}

		private void OwnerLayoutChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			UpdateBounds();
		}

		private void OwnerWindow_Closed(object sender, EventArgs e)
		{
			ownerWindow.Closed -= OwnerWindow_Closed;
			ownerWindow.IsVisibleChanged -= OwnerLayoutChanged;
			ownerWindow.Loaded -= OwnerLayoutChanged;
			ownerWindow.LocationChanged -= OwnerLayoutChanged;
			ownerWindow.SizeChanged -= OwnerLayoutChanged;
			ownerWindow.StateChanged -= OwnerLayoutChanged;
			targetHost.IsVisibleChanged -= OwnerLayoutChanged;
			targetHost.SizeChanged -= OwnerLayoutChanged;

			Close();
		}

		private void UpdateBounds()
		{
			if (!ownerWindow.IsLoaded || !ownerWindow.IsVisible || ownerWindow.WindowState == WindowState.Minimized ||
				!targetHost.IsVisible || targetHost.ActualWidth <= 0 || targetHost.ActualHeight <= 0 ||
				PresentationSource.FromVisual(targetHost) == null)
			{
				if (IsVisible)
				{
					Hide();
				}

				return;
			}

			var topLeftPhysical = targetHost.PointToScreen(new Point(0, 0));
			var topLeftDip = ownerWindow.TransformFromPhysical(topLeftPhysical.X, topLeftPhysical.Y);

			Left = topLeftDip.X;
			Top = topLeftDip.Y;
			Width = targetHost.ActualWidth;
			Height = targetHost.ActualHeight;

			if (!IsVisible)
			{
				Show();
			}
		}
	}
}
