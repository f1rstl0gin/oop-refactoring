class Shape {
  area() {
    throw "override";
  }
}

class Circle extends Shape {
  constructor(r) {
    super();
    if (r < 0) throw "invalid";
    this.r = r;
  }

  area() {
    return Math.PI * this.r * this.r;
  }
}

class Rectangle extends Shape {
  constructor(w, h) {
    super();
    if (w < 0 || h < 0) throw "invalid";
    this.w = w;
    this.h = h;
  }

  area() {
    return this.w * this.h;
  }
}

class Logger {
  log(msg) {
    console.log(msg);
  }
}

class ShapeService {
  constructor() {
    this.logger = new Logger();
  }

  process(shape) {
    const result = shape.area();
    this.logger.log("Area = " + result);
  }
}