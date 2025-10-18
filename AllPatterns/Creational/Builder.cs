namespace Creational;

public class ProductParts
{
    public string PartA { get; set; }
    public string PartB { get; set; }
    public string PartC { get; set; }
}

public interface IBuilder
{
    void BuildPartA();
    void BuildPartB();
    void BuildPartC();
    ProductParts GetProduct();
}

// Builds complex objects step by step
// building optional parameters
// Can also be constructed using Fluent interface
public class ConcreteBuilder : IBuilder
{
    private ProductParts _product = new ProductParts();

    public void BuildPartA() => _product.PartA = "PartA";
    public void BuildPartB() => _product.PartB = "PartB";
    public void BuildPartC() => _product.PartC = "PartC";

    public ProductParts GetProduct()
    {
        ProductParts result = _product;
        _product = new ProductParts();  // Reset
        return result;
    }
}

public class Director
{
    private IBuilder _builder;

    public Director(IBuilder builder) => _builder = builder;

    public void Construct()
    {
        _builder.BuildPartA();
        _builder.BuildPartB();
        _builder.BuildPartC();
    }
}