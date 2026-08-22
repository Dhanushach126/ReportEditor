using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using ReportFusion.Models;

namespace ReportFusion.Controls
{
    public class SelectionAdorner : Adorner
    {
        private const double HandleSize = 8.0;
        private readonly VisualCollection _visualChildren;
        private readonly Thumb _topLeft;
        private readonly Thumb _topCenter;
        private readonly Thumb _topRight;
        private readonly Thumb _middleRight;
        private readonly Thumb _bottomRight;
        private readonly Thumb _bottomCenter;
        private readonly Thumb _bottomLeft;
        private readonly Thumb _middleLeft;
        private readonly Thumb _moveThumb;

        private readonly OverlayElement _overlay;
        private readonly Action _onModified;

        public SelectionAdorner(UIElement adornedElement, OverlayElement overlay, Action onModified)
            : base(adornedElement)
        {
            _overlay = overlay;
            _onModified = onModified;
            _visualChildren = new VisualCollection(this);

            // Move handler (transparent body)
            _moveThumb = CreateMoveThumb();
            _visualChildren.Add(_moveThumb);

            // 8 Resize handles
            _topLeft = CreateResizeThumb(Cursors.SizeNWSE, OnTopLeftDrag);
            _topCenter = CreateResizeThumb(Cursors.SizeNS, OnTopCenterDrag);
            _topRight = CreateResizeThumb(Cursors.SizeNESW, OnTopRightDrag);
            _middleRight = CreateResizeThumb(Cursors.SizeWE, OnMiddleRightDrag);
            _bottomRight = CreateResizeThumb(Cursors.SizeNWSE, OnBottomRightDrag);
            _bottomCenter = CreateResizeThumb(Cursors.SizeNS, OnBottomCenterDrag);
            _bottomLeft = CreateResizeThumb(Cursors.SizeNESW, OnBottomLeftDrag);
            _middleLeft = CreateResizeThumb(Cursors.SizeWE, OnMiddleLeftDrag);

            _visualChildren.Add(_topLeft);
            _visualChildren.Add(_topCenter);
            _visualChildren.Add(_topRight);
            _visualChildren.Add(_middleRight);
            _visualChildren.Add(_bottomRight);
            _visualChildren.Add(_bottomCenter);
            _visualChildren.Add(_bottomLeft);
            _visualChildren.Add(_middleLeft);
        }

        private Thumb CreateMoveThumb()
        {
            var thumb = new Thumb
            {
                Cursor = Cursors.SizeAll,
                Opacity = 0.0
            };
            thumb.DragDelta += OnMoveDrag;
            return thumb;
        }

        private Thumb CreateResizeThumb(Cursor cursor, DragDeltaEventHandler dragHandler)
        {
            var thumb = new Thumb
            {
                Cursor = cursor,
                Width = HandleSize,
                Height = HandleSize,
                Background = new SolidColorBrush(Color.FromRgb(59, 130, 246)),
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(1.5),
                Template = CreateHandleTemplate()
            };
            thumb.DragDelta += dragHandler;
            return thumb;
        }

        private static System.Windows.Controls.ControlTemplate CreateHandleTemplate()
        {
            var template = new System.Windows.Controls.ControlTemplate(typeof(Thumb));
            var factory = new FrameworkElementFactory(typeof(System.Windows.Shapes.Rectangle));
            factory.SetValue(System.Windows.Shapes.Rectangle.FillProperty, new TemplateBindingExtension(Thumb.BackgroundProperty));
            factory.SetValue(System.Windows.Shapes.Rectangle.StrokeProperty, new TemplateBindingExtension(Thumb.BorderBrushProperty));
            factory.SetValue(System.Windows.Shapes.Rectangle.StrokeThicknessProperty, 1.5);
            factory.SetValue(System.Windows.Shapes.Rectangle.RadiusXProperty, 1.0);
            factory.SetValue(System.Windows.Shapes.Rectangle.RadiusYProperty, 1.0);
            template.VisualTree = factory;
            return template;
        }

        protected override int VisualChildrenCount => _visualChildren.Count;
        protected override Visual GetVisualChild(int index) => _visualChildren[index];

        protected override Size ArrangeOverride(Size finalSize)
        {
            double halfHandle = HandleSize / 2;

            // Move body spans entire element
            _moveThumb.Arrange(new Rect(0, 0, finalSize.Width, finalSize.Height));

            // Arrange 8 resize handles around bounds
            _topLeft.Arrange(new Rect(-halfHandle, -halfHandle, HandleSize, HandleSize));
            _topCenter.Arrange(new Rect(finalSize.Width / 2 - halfHandle, -halfHandle, HandleSize, HandleSize));
            _topRight.Arrange(new Rect(finalSize.Width - halfHandle, -halfHandle, HandleSize, HandleSize));
            _middleRight.Arrange(new Rect(finalSize.Width - halfHandle, finalSize.Height / 2 - halfHandle, HandleSize, HandleSize));
            _bottomRight.Arrange(new Rect(finalSize.Width - halfHandle, finalSize.Height - halfHandle, HandleSize, HandleSize));
            _bottomCenter.Arrange(new Rect(finalSize.Width / 2 - halfHandle, finalSize.Height - halfHandle, HandleSize, HandleSize));
            _bottomLeft.Arrange(new Rect(-halfHandle, finalSize.Height - halfHandle, HandleSize, HandleSize));
            _middleLeft.Arrange(new Rect(-halfHandle, finalSize.Height / 2 - halfHandle, HandleSize, HandleSize));

            return finalSize;
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            // Draw bounding selection outline
            var pen = new Pen(new SolidColorBrush(Color.FromArgb(200, 59, 130, 246)), 1.5)
            {
                DashStyle = DashStyles.Dash
            };
            drawingContext.DrawRectangle(null, pen, new Rect(0, 0, AdornedElement.RenderSize.Width, AdornedElement.RenderSize.Height));
        }

        private void OnMoveDrag(object sender, DragDeltaEventArgs e)
        {
            _overlay.X = Math.Max(0, _overlay.X + e.HorizontalChange);
            _overlay.Y = Math.Max(0, _overlay.Y + e.VerticalChange);
            _onModified?.Invoke();
        }

        private void OnBottomRightDrag(object sender, DragDeltaEventArgs e)
        {
            _overlay.Width = Math.Max(10, _overlay.Width + e.HorizontalChange);
            _overlay.Height = Math.Max(10, _overlay.Height + e.VerticalChange);
            _onModified?.Invoke();
        }

        private void OnMiddleRightDrag(object sender, DragDeltaEventArgs e)
        {
            _overlay.Width = Math.Max(10, _overlay.Width + e.HorizontalChange);
            _onModified?.Invoke();
        }

        private void OnBottomCenterDrag(object sender, DragDeltaEventArgs e)
        {
            _overlay.Height = Math.Max(10, _overlay.Height + e.VerticalChange);
            _onModified?.Invoke();
        }

        private void OnTopCenterDrag(object sender, DragDeltaEventArgs e)
        {
            double newHeight = _overlay.Height - e.VerticalChange;
            if (newHeight >= 10)
            {
                _overlay.Y += e.VerticalChange;
                _overlay.Height = newHeight;
                _onModified?.Invoke();
            }
        }

        private void OnMiddleLeftDrag(object sender, DragDeltaEventArgs e)
        {
            double newWidth = _overlay.Width - e.HorizontalChange;
            if (newWidth >= 10)
            {
                _overlay.X += e.HorizontalChange;
                _overlay.Width = newWidth;
                _onModified?.Invoke();
            }
        }

        private void OnTopLeftDrag(object sender, DragDeltaEventArgs e)
        {
            OnTopCenterDrag(sender, e);
            OnMiddleLeftDrag(sender, e);
        }

        private void OnTopRightDrag(object sender, DragDeltaEventArgs e)
        {
            OnTopCenterDrag(sender, e);
            OnMiddleRightDrag(sender, e);
        }

        private void OnBottomLeftDrag(object sender, DragDeltaEventArgs e)
        {
            OnBottomCenterDrag(sender, e);
            OnMiddleLeftDrag(sender, e);
        }
    }
}
