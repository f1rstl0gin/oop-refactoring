from abc import ABC, abstractmethod
import math

class Shape(ABC):
    @abstractmethod
    def area(self):
        pass

class Circle(Shape):
    def __init__(self, r):
        if r < 0:
            raise ValueError()
        self.r = r

    def area(self):
        return math.pi * self.r * self.r
    
class Rectangle(Shape):
    def __init__(self, w, h):
        if w < 0 or h < 0:
            raise ValueError()
        self.w = w
        self.h = h

    def area(self):
        return self.w * self.h
    
class Logger:
    def log(self, msg):
        print(msg)

class ShapeService:
    def __init__(self):
        self.logger = Logger()

    def process(self, shape):
        result = shape.area()
        self.logger.log(f"Area = {result}")

