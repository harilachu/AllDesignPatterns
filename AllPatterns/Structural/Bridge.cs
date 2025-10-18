// Decouples abstraction from its implementation so that the two can vary independently.
namespace Structural.Bridge
{
    // Implementor
    public interface IRenderer
    {
        string RenderCircle(float radius);
    }

    // Concrete Implementor A
    public class VectorRenderer : IRenderer
    {
        public string RenderCircle(float radius)
        {
            return $"Drawing a circle of radius {radius} using Vector Renderer";
        }
    }

    // Concrete Implementor B
    public class RasterRenderer : IRenderer
    {
        public string RenderCircle(float radius)
        {
            return $"Drawing a circle of radius {radius} using Raster Renderer";
        }
    }

    // Abstraction
    public abstract class Shape
    {
        protected IRenderer renderer;

        protected Shape(IRenderer renderer)
        {
            this.renderer = renderer;
        }

        public abstract string Draw();
    }

    // Refined Abstraction
    public class Circle : Shape
    {
        private float radius;

        public Circle(IRenderer renderer, float radius) : base(renderer)
        {
            this.radius = radius;
        }

        public override string Draw()
        {
            return renderer.RenderCircle(radius);
        }
    }
}