//1

//interface İOutput
//{
//    void Show();
//    void Show(string info);
//}

//class Array : İOutput
//{
//    private int[] _array;
//    private int _index;

//    public Array()
//    {
//        _array = new int[10];
//        _index = 0;
//        for (int i = 0; i < _array.Length; i++)
//        {
//            _array[i] = i + 1;
//        }
//    }

//    public void Show()
//    {
//        foreach(int i in _array)
//        {
//            Console.Write(i + " ");
//        }
//        Console.WriteLine();
//    }

//    public void Show(string info)
//    {
//        Console.WriteLine($"Array Show: {info}");
//        Show();
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Array array = new Array();
//        array.Show();
//        Console.WriteLine();
//        array.Show("This is an array of integers.");
//    }
//}

//2

//interface IMath
//{
//    int Max();
//    int Min();
//    float Avg();
//    bool Search(int value);
//}

//class Array : IMath
//{

//    private int[] _array;
//    private int _index;

//    public Array()
//    {
//        _array = new int[10];
//        _index = 0;
//        for (int i = 0; i < _array.Length; i++)
//        {
//            _array[i] = i + 1;
//        }
//    }
//    public int Max()
//    {
//        int max = _array[0];
//        for (int i = 1; i < _array.Length; i++)
//        {
//            if (_array[i] > max)
//                max = _array[i];
//        }
//        return max;
//    }
//    public int Min()
//    {
//        int min = _array[0];
//        for (int i = 1; i < _array.Length; i++)
//        {
//            if (_array[i] < min)
//                min = _array[i];
//        }
//        return min;
//    }
//    public float Avg()
//    {
//        float sum = 0;
//        for (int i = 0; i < _array.Length; i++)
//        {
//            sum += _array[i];
//        }
//        return sum / _array.Length;
//    }
//    public bool Search(int value)
//    {
//        for (int i = 0; i < _array.Length; i++)
//        {
//            if (_array[i] == value)
//                return true;
//        }
//        return false;
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Array array = new Array();
//        Console.WriteLine($"Max:    {array.Max()}");
//        Console.WriteLine($"Min:    {array.Min()}");
//        Console.WriteLine($"Avg:    {array.Avg()}");
//        Console.WriteLine($"Search: {array.Search(5)}");
//    }
//}

//3

//interface ISort
//{
//    void SortAsc();
//    void SortDesc();
//    void SortByParam(bool param);
//}

//class Array : ISort
//{
//    private int[] _array;
//    private int _index;
//    public Array()
//    {
//        _array = new int[10];
//        Random rand = new Random();
//        for (int i = 0; i < _array.Length; i++)
//        {
//            _array[i] = rand.Next(1, 101);
//        }
//    }
//    public void SortAsc()
//    {
//        int tmp;
//        for (int i = 0; i < _array.Length - 1; i++)
//        {
//            for (int j = i + 1; j < _array.Length; j++)
//            {
//                if (_array[i] > _array[j])
//                {
//                    tmp = _array[i];
//                    _array[i] = _array[j];
//                    _array[j] = tmp;
//                }
//            }
//        }
//    }
//    public void SortDesc()
//    {
//        int tmp;
//        for (int i = 0; i < _array.Length - 1; i++)
//        {
//            for (int j = i + 1; j < _array.Length; j++)
//            {
//                if (_array[i] < _array[j])
//                {
//                    tmp = _array[i];
//                    _array[i] = _array[j];
//                    _array[j] = tmp;
//                }
//            }
//        }
//    }
//    public void SortByParam(bool param)
//    {
//        if (param)
//            SortAsc();
//        else
//            SortDesc();
//    }
//    public void Show()
//    {
//        foreach (int i in _array)
//        {
//            Console.Write(i + " ");
//        }
//        Console.WriteLine();
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Array array = new Array();
//        Console.WriteLine("Original array:");
//        array.Show();
//        Console.WriteLine("Sorted array (ascending):");
//        array.SortAsc();
//        array.Show();
//        Console.WriteLine("Sorted array (descending):");
//        array.SortDesc();
//        array.Show();
//        Console.WriteLine("Sorted array (by parameter):");
//        array.SortByParam(true);
//        array.Show();
//    }
//}

//4

//interface IShape
//{
//    double CalculateArea();
//    double CalculatePerimeter();
//}
//class Circle : IShape
//{
//    private double _radius;

//    public Circle(double radius)
//    {
//        _radius = radius;
//    }

//    public double CalculateArea()
//    {
//        return Math.PI * _radius * _radius;
//    }

//    public double CalculatePerimeter()
//    {
//        return 2 * Math.PI * _radius;
//    }
//}
//class Rectangle : IShape
//{
//    private double _width;
//    private double _height;
//    public Rectangle(double width, double height)
//    {
//        _width = width;
//        _height = height;
//    }
//    public double CalculateArea()
//    {
//        return _width * _height;
//    }
//    public double CalculatePerimeter()
//    {
//        return 2 * (_width + _height);
//    }
//}
//class Triangle : IShape // Здесь я мог использовать формулу Герона для вычисления площади треугольника, но я решил использовать основание и высоту, так как в c++ мы не использовали sgrt и не проходили его в принципе :)
//{
//    private double _a;
//    private double _b;
//    private double _c;
//    private double height;
//    public Triangle(double a, double b, double c, double height)
//    {
//        this._a = a;
//        this._b = b;
//        this._c = c;
//        this.height = height;
//    }
//    public double CalculateArea()
//    {
//        return (this._c * height) / 2;
//    }
//    public double CalculatePerimeter()
//    {
//        return _a + _b + _c;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        IShape circle = new Circle(5);
//        Console.WriteLine($"Circle Area:                {circle.CalculateArea()}");
//        Console.WriteLine($"Circle Perimeter:           {circle.CalculatePerimeter()}");
//        IShape rectangle = new Rectangle(4, 6);
//        Console.WriteLine($"Rectangle Area:             {rectangle.CalculateArea()}");
//        Console.WriteLine($"Rectangle Perimeter:        {rectangle.CalculatePerimeter()}");
//        IShape triangle = new Triangle(3, 4, 5, 2.4);
//        Console.WriteLine($"Triangle Area:              {triangle.CalculateArea()}");
//        Console.WriteLine($"Triangle Perimeter:         {triangle.CalculatePerimeter()}");
//    }
//}

//5

//interface IDrivable
//{
//    void StartEngine();
//    void StopEngine();
//    void Drive();
//}

//class Car : IDrivable
//{
//    public void StartEngine()
//    {
//        Console.WriteLine("Car engine started.");
//    }
//    public void StopEngine()
//    {
//        Console.WriteLine("Car engine stopped.");
//    }
//    public void Drive()
//    {
//        Console.WriteLine("Car is driving.");
//    }
//}
//class Motorcycle : IDrivable
//{
//    public void StartEngine()
//    {
//        Console.WriteLine("Motorcycle engine started.");
//    }
//    public void StopEngine()
//    {
//        Console.WriteLine("Motorcycle engine stopped.");
//    }
//    public void Drive()
//    {
//        Console.WriteLine("Motorcycle is driving.");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        IDrivable car = new Car();
//        car.StartEngine();
//        car.Drive();
//        car.StopEngine();
//        IDrivable motorcycle = new Motorcycle();
//        motorcycle.StartEngine();
//        motorcycle.Drive();
//        motorcycle.StopEngine();
//    }
//}