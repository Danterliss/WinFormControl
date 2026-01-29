using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using HelixToolkit.Wpf;

namespace HostingWpfUserControlInWf
{
    public partial class MyUserControl : UserControl
    {
        public double cameraRotationX = 0;
        public double cameraRotationY = 0;
        public Point prevMousePos;
        public int numPointsX = 40;
        public int numPointsY = 40;
        public GeometryModel3D cubeModel = new GeometryModel3D();
        public GeometryModel3D line = new GeometryModel3D();
        public GeometryModel3D surfaceModel = new GeometryModel3D();
        public SphereVisual3D sphereVisual = new SphereVisual3D();
        public ModelVisual3D functionModel = new ModelVisual3D();
        Model3DGroup modelGroup = new Model3DGroup();
        AmbientLight ambLight = new AmbientLight();

        public MyPoint3D[] myPoint = new MyPoint3D[1600];
        public PerspectiveCamera camera = new PerspectiveCamera();
        public int a;

        public MyUserControl()
        {
            InitializeComponent();
            AddCamera();
            Light();
            SetupEventHandlers();
            DE();
            FG();
        }
        public void DE()
        {
            AddCamera();
            Light();
            
            MeshGeometry3D mesh = new MeshGeometry3D();
            mesh.Positions.Add(new Point3D(-1, -1, -1));
            mesh.Positions.Add(new Point3D(1, -1, -1));
            mesh.Positions.Add(new Point3D(1, 1, -1));
            mesh.Positions.Add(new Point3D(-1, 1, -1));
            mesh.Positions.Add(new Point3D(-1, -1, 1));
            mesh.Positions.Add(new Point3D(1, -1, 1));
            mesh.Positions.Add(new Point3D(1, 1, 1));
            mesh.Positions.Add(new Point3D(-1, 1, 1));

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(0);

            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(5);
            mesh.TriangleIndices.Add(6);
            mesh.TriangleIndices.Add(6);
            mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(1);

            mesh.TriangleIndices.Add(5);
            mesh.TriangleIndices.Add(4);
            mesh.TriangleIndices.Add(7);
            mesh.TriangleIndices.Add(7);
            mesh.TriangleIndices.Add(6);
            mesh.TriangleIndices.Add(5);

            mesh.TriangleIndices.Add(4);
            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(7);
            mesh.TriangleIndices.Add(4);

            mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(6);
            mesh.TriangleIndices.Add(6);
            mesh.TriangleIndices.Add(7);
            mesh.TriangleIndices.Add(3);

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(4);
            mesh.TriangleIndices.Add(5);
            mesh.TriangleIndices.Add(5);
            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(0);

            DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(Colors.Red));
            cubeModel = new GeometryModel3D(mesh, material);
            ModelVisual3D cube = new ModelVisual3D();
            cube.Content = cubeModel;

            re();

            HostingWpfUserControlInWf.Children.Add(cube);
        }
        private void FG()
        {
            AddCamera();
            Light();

            MeshGeometry3D mesh = new MeshGeometry3D();
            mesh.Positions.Add(new Point3D(-1, -1, -1));
            mesh.Positions.Add(new Point3D(-1.05, -1.05, 1.05));
            mesh.Positions.Add(new Point3D(-1, -1, 4));
            mesh.Positions.Add(new Point3D(1.05, -1.05, -1.05));
            mesh.Positions.Add(new Point3D(4, -1, -1));
            mesh.Positions.Add(new Point3D(-1.05, 1.05, -1.05));
            mesh.Positions.Add(new Point3D(-1, 4, -1));

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(2);

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(4);

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(5);
            mesh.TriangleIndices.Add(6);

            DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(Colors.Black));
            line = new GeometryModel3D(mesh, material);
            ModelVisual3D line1 = new ModelVisual3D();
            line1.Content = line;
            line.BackMaterial = material;
            re();

            HostingWpfUserControlInWf.Children.Add(line1);
        }

        private void re()
        {
            TranslateTransform3D toRight = new TranslateTransform3D();
            toRight.OffsetX = 9;
            toRight.OffsetY = -4;
            cubeModel.Transform = toRight;
            line.Transform = toRight;
        }
        private void Light()
        {
            ambLight = new AmbientLight();
            modelGroup = new Model3DGroup();
            modelGroup.Children.Add(ambLight);
            ModelVisual3D modelVisual = new ModelVisual3D();
            modelVisual.Content = modelGroup;
            HostingWpfUserControlInWf.Children.Add(modelVisual);
        }
        private void AddCamera()
        {
            camera.Position = new Point3D(0, 0, 30); 
            camera.LookDirection = new Vector3D(0, 0, -1);
            camera.UpDirection = new Vector3D(0, 1, 0); 
            HostingWpfUserControlInWf.Camera = camera;
        }
        
        private void CreateAndAnimateFallingSphere(int mausex)
        {
            double x;
            x = mausex;
            sphereVisual = new SphereVisual3D();
            sphereVisual.Radius = 1;
            sphereVisual.Material = Materials.Black;

            Point3D center = new Point3D(x, 0, 10); 
            Vector3D center1 = new Vector3D(x, 0, 10);
            sphereVisual.Transform = new TranslateTransform3D(center1);

            HostingWpfUserControlInWf.Children.Add(sphereVisual);

            DoubleAnimation animation = new DoubleAnimation();
            animation.From = center.Z;
            animation.To = 0;
            animation.Duration = TimeSpan.FromSeconds(2);

            animation.Completed += (s, e) =>
            {
                HostingWpfUserControlInWf.Children.Remove(sphereVisual);
            };

            sphereVisual.Transform.BeginAnimation(TranslateTransform3D.OffsetZProperty, animation);
            GHY(x);
            AddFunctionSurface1();
        }


        private void mass(int a)
        {
            int xmin = -2;
            int ymin = -2;
            double step = 0.1;
            double x, y, z = 0.0, g = 2.0;
            int count = 0;
            for (int i = 0; i < numPointsX; i++)
            {
               x = xmin + i * step;
               for (int j = 0; j < numPointsY; j++)
               {
                    y = ymin + j * step;
                    switch (a)
                    {
                        case 1:
                            z = x * x + y * y;
                            break;
                        case 2:
                            z = Math.Sin(x) - 4 + Math.Cos(y) * 3;
                            break;
                        case 3:
                            z = (Math.Sin(x * x) + 2 * y);
                            break;
                        case 4:
                            z = x * x - y * y;
                            break;
                        case 5:
                            z = Math.Pow((4 - Math.Sqrt(x * x + y * y)), g) - 3;
                            break;

                    }
                    myPoint[count] = new MyPoint3D(x, y, z);
                    count++;
               }
            }
            
        }
        private void GHY(double centerX)
        {
            double x = centerX;
            
            double yu, k;
            for (int i = 0; i < 1600; i++)
            {
                yu = 1.2;
                k = 0.05;
                if ((myPoint[i].X - x)* (myPoint[i].X - x)  + myPoint[i].Y * myPoint[i].Y <= 1.2)
                {
                    while ((myPoint[i].X - x) * (myPoint[i].X - x) + myPoint[i].Y * myPoint[i].Y <= yu)
                    {
                        
                        myPoint[i].Z = - k;
                        yu -= 0.05;
                        k += 0.06;
                    }
                }
                
            }
        }
        protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Right)
            {
                Point mousePosition = e.GetPosition(HostingWpfUserControlInWf);
                double mouseX = mousePosition.X;
                if(mouseX < 750)
                    CreateAndAnimateFallingSphere(-1);
                else if(mouseX > 750 &&  mouseX < 780)
                    CreateAndAnimateFallingSphere(0);
                else if(mouseX > 780)
                    CreateAndAnimateFallingSphere(1);
            }
        }

        public ModelVisual3D AddFunctionSurface(int a)
        {
            this.a = a;
            mass(a);
            return AddFunctionSurface1();
        }

        public ModelVisual3D AddFunctionSurface1()
        {
            HostingWpfUserControlInWf.Children.Remove(functionModel);
            MeshGeometry3D mesh = new MeshGeometry3D();

            int count = 0;
            for (int i = 0; i < numPointsX; i++)
            {
                for (int j = 0; j < numPointsY; j++)
                {
                    mesh.Positions.Add(new Point3D(myPoint[count].X, myPoint[count].Y, myPoint[count].Z));
                    mesh.TextureCoordinates.Add(new Point((double)i / (numPointsX - 1), (double)j / (numPointsY - 1)));
                    count++;
                }
            }
            //myPoint = new MyPoint3D[1600];
            for (int i = 0; i < numPointsX - 1; i++)
            {
                for (int j = 0; j < numPointsY - 1; j++)
                {
                    int currentRow = i * numPointsY;
                    int nextRow = (i + 1) * numPointsY;

                    mesh.TriangleIndices.Add(currentRow + j);
                    mesh.TriangleIndices.Add(nextRow + j);
                    mesh.TriangleIndices.Add(currentRow + j + 1);

                    mesh.TriangleIndices.Add(currentRow + j + 1);
                    mesh.TriangleIndices.Add(nextRow + j);
                    mesh.TriangleIndices.Add(nextRow + j + 1);
                    
                    mesh.TriangleIndices.Add(currentRow + j);
                    mesh.TriangleIndices.Add(nextRow + j + 1);
                    mesh.TriangleIndices.Add(nextRow + j);

                    mesh.TriangleIndices.Add(currentRow + j);
                    mesh.TriangleIndices.Add(currentRow + j + 1);
                    mesh.TriangleIndices.Add(nextRow + j + 1);
                    
                }
            }

            LinearGradientBrush gradientBrush = new LinearGradientBrush();
            gradientBrush.StartPoint = new Point(0, 0);
            gradientBrush.EndPoint = new Point(1, 0);

            gradientBrush.GradientStops.Add(new GradientStop(Colors.Yellow, 0.2));
            gradientBrush.GradientStops.Add(new GradientStop(Colors.Red, 0.5));
            gradientBrush.GradientStops.Add(new GradientStop(Colors.Green, 0.7)); 
            gradientBrush.GradientStops.Add(new GradientStop(Colors.Blue, 1.0)); 

            Material material = new DiffuseMaterial(gradientBrush);

            surfaceModel = new GeometryModel3D(mesh, material);

            
            functionModel.Content = surfaceModel;

            HostingWpfUserControlInWf.Children.Add(functionModel);
            return functionModel;
        }
       
        private void SetupEventHandlers()
        {
            HostingWpfUserControlInWf.MouseDown += Viewport_MouseDown;
            HostingWpfUserControlInWf.MouseMove += Viewport_MouseMove;
            HostingWpfUserControlInWf.MouseUp += Viewport_MouseUp;
        }

        private void Viewport_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Mouse.Capture(HostingWpfUserControlInWf, CaptureMode.Element);
                prevMousePos = e.GetPosition(HostingWpfUserControlInWf);
            }
        }

        private void Viewport_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                RotateCamera(e.GetPosition(HostingWpfUserControlInWf));
            }
        }
        private void Viewport_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Mouse.Capture(HostingWpfUserControlInWf, CaptureMode.None);
        }

        private void RotateCamera(Point currentMousePos)
        {
            double deltaX = currentMousePos.X - prevMousePos.X;
            double deltaY = currentMousePos.Y - prevMousePos.Y;

            double rotationSpeed = 0.3;
            cameraRotationX -= rotationSpeed * deltaY;
            cameraRotationY -= rotationSpeed * deltaX;
            cameraRotationY = Math.Max(-90, Math.Min(90, cameraRotationY));

            Vector3D position = new Vector3D(0, 0, 0);
            Transform3DGroup transform = new Transform3DGroup();
            transform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), cameraRotationX)));
            transform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), cameraRotationY)));
            transform.Children.Add(new TranslateTransform3D(position));

            surfaceModel.Transform = transform;
            cubeModel.Transform = transform;
            line.Transform = transform;

            TranslateTransform3D toRight = new TranslateTransform3D();
            toRight.OffsetX = 9;
            toRight.OffsetY = -4;


            cubeModel.Transform = toRight;
            line.Transform = toRight;

            cubeModel.Transform = new Transform3DGroup()
            {
                Children = new Transform3DCollection()
                {
                    transform,
                    toRight
                }
            };
            line.Transform = new Transform3DGroup()
            {
                Children = new Transform3DCollection()
                {
                    transform,
                    toRight
                }
            };

            prevMousePos = currentMousePos;
        }
        
    }
}