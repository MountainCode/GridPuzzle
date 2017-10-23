using System;

public class TestShapeFinder : IShapeFinder {
  public Shape FindShape(Grid grid) {
    return Shape.Rectangle;
  }
}
