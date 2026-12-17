using System.Drawing;
using TagsCloudVisualization.Layout;

namespace TagsCloudVisualization.Layout.Interfaces;

public interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, RectangleGrid grid);
}