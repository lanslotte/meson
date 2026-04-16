using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MesonApp.Converters
{
    public class LinkArrowConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ObservableCollection<Point> points && points.Count >= 2)
            {
                var geometry = new PathGeometry();
                var figure = new PathFigure { StartPoint = points[0] };
                for (int i = 1; i < points.Count; i++)
                    figure.Segments.Add(new LineSegment(points[i], true));
                geometry.Figures.Add(figure);

                // 绘制箭头（基于最后一个线段）
                Point start = points[points.Count - 2];
                Point end = points[points.Count - 1];
                Vector dir = end - start;
                if (dir.Length > 0)
                {
                    dir.Normalize();
                    double arrowSize = 8;
                    Vector perp = new Vector(-dir.Y, dir.X) * arrowSize * 0.5;
                    Point arrowBase = end - dir * arrowSize;
                    Point left = arrowBase + perp;
                    Point right = arrowBase - perp;

                    var arrowFig = new PathFigure { StartPoint = left };
                    arrowFig.Segments.Add(new LineSegment(end, true));
                    arrowFig.Segments.Add(new LineSegment(right, true));
                    arrowFig.IsClosed = true;
                    geometry.Figures.Add(arrowFig);
                }
                return geometry;
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
