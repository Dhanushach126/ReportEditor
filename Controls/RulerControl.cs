using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ReportFusion.Controls
{
    public class RulerControl : Control
    {
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(nameof(Orientation), typeof(Orientation), typeof(RulerControl),
                new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ZoomProperty =
            DependencyProperty.Register(nameof(Zoom), typeof(double), typeof(RulerControl),
                new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TrackerPositionProperty =
            DependencyProperty.Register(nameof(TrackerPosition), typeof(double), typeof(RulerControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public double Zoom
        {
            get => (double)GetValue(ZoomProperty);
            set => SetValue(ZoomProperty, value);
        }

        public double TrackerPosition
        {
            get => (double)GetValue(TrackerPositionProperty);
            set => SetValue(TrackerPositionProperty, value);
        }

        private readonly Typeface _typeface = new Typeface("Segoe UI");
        private readonly Pen _majorTickPen = new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
        private readonly Pen _minorTickPen = new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0);
        private readonly Pen _trackerPen = new Pen(new SolidColorBrush(Color.FromRgb(59, 130, 246)), 1.5);
        private readonly Brush _textBrush = new SolidColorBrush(Color.FromRgb(148, 163, 184));
        private readonly Brush _bgBrush = new SolidColorBrush(Color.FromRgb(15, 23, 42));

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            // Draw Background
            dc.DrawRectangle(_bgBrush, null, new Rect(0, 0, ActualWidth, ActualHeight));

            double pixelInterval = 10.0; // Minor tick every 10 px
            double majorInterval = 50.0; // Major tick every 50 px

            if (Orientation == Orientation.Horizontal)
            {
                double width = ActualWidth;
                for (double pos = 0; pos < width / Zoom; pos += pixelInterval)
                {
                    double screenPos = pos * Zoom;
                    bool isMajor = (int)Math.Round(pos) % (int)majorInterval == 0;
                    double tickHeight = isMajor ? 12 : 5;

                    dc.DrawLine(isMajor ? _majorTickPen : _minorTickPen,
                        new Point(screenPos, ActualHeight - tickHeight),
                        new Point(screenPos, ActualHeight));

                    if (isMajor && pos > 0)
                    {
                        var formattedText = new FormattedText(
                            ((int)pos).ToString(),
                            CultureInfo.InvariantCulture,
                            FlowDirection.LeftToRight,
                            _typeface,
                            8.5,
                            _textBrush,
                            1.0);

                        dc.DrawText(formattedText, new Point(screenPos + 2, 2));
                    }
                }

                // Draw tracker cursor tick
                if (TrackerPosition >= 0 && TrackerPosition <= ActualWidth)
                {
                    dc.DrawLine(_trackerPen,
                        new Point(TrackerPosition * Zoom, 0),
                        new Point(TrackerPosition * Zoom, ActualHeight));
                }
            }
            else // Vertical
            {
                double height = ActualHeight;
                for (double pos = 0; pos < height / Zoom; pos += pixelInterval)
                {
                    double screenPos = pos * Zoom;
                    bool isMajor = (int)Math.Round(pos) % (int)majorInterval == 0;
                    double tickWidth = isMajor ? 12 : 5;

                    dc.DrawLine(isMajor ? _majorTickPen : _minorTickPen,
                        new Point(ActualWidth - tickWidth, screenPos),
                        new Point(ActualWidth, screenPos));

                    if (isMajor && pos > 0)
                    {
                        var formattedText = new FormattedText(
                            ((int)pos).ToString(),
                            CultureInfo.InvariantCulture,
                            FlowDirection.LeftToRight,
                            _typeface,
                            8.0,
                            _textBrush,
                            1.0);

                        dc.PushTransform(new RotateTransform(-90, 2, screenPos + 2));
                        dc.DrawText(formattedText, new Point(2, screenPos + 2));
                        dc.Pop();
                    }
                }

                // Draw tracker cursor tick
                if (TrackerPosition >= 0 && TrackerPosition <= ActualHeight)
                {
                    dc.DrawLine(_trackerPen,
                        new Point(0, TrackerPosition * Zoom),
                        new Point(ActualWidth, TrackerPosition * Zoom));
                }
            }
        }
    }
}
