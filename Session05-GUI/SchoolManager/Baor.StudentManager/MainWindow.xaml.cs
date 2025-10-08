using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Baor.StudentManager.DAL.Entities;

namespace Baor.StudentManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    // MỖI MÀN HÌNH TA DESIGN BẢN CHẤT LÀ 1 CLASS
    // CLASS NÀY DẠNG HCN DÀI RỘNG, ĂN THEO MÀN HÌNH CHUẨN CỦA HĐH WINDOWS, NÓ LÀ CLASS CON MÀN HÌNH CHUẨN CỦA WINDOWS
    // JAVA               class Dog         extends Pet
    // class Window có các hàm ... 
    //                  có phần render ra UI trên desktop của mình, phần này mình ko cần lo, HĐH lo, bạn chỉ cần gọi hàm .Show() là xong .ShowDialog()
    //FE: overlay & modal 
    public partial class MainWindow : Window // class đại diện mỗi cửa số trong hđh WINDOWS
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ShowDetailButton_Click(object sender, RoutedEventArgs e)
        {
            // show màn hình detail, nó là 1 class, vậy ta cần khai báo biến, và new nó, sau đó gọi hàm render 
            // DetailWindow detail = new DetailWindow
            DetailWindow detail = new(); // mày kế thừa class Window chuẩn nên mày có sẵn hàm Show() và hàm ShowDialog()
            //detail.ShowDialog(); // phải tắt detail mới về đc main
            detail.Show();
            // ẩn thằng main đi
            //this.Hide(); // class Window chuẩn có Show() thì có hàm Hide()

            // ẩn login và show main, từ main sang detail
        }

        private void QuitButton_Click(object sender, RoutedEventArgs e)
        {
            // nhấn nút quit tắt app
            // trước khi quirt, hỏi 1 câu, Are you sure?
            // khi xóa phải confirm?? -> quên thì trừ điểm
            // học kĩ thuật viết confirm
            // OOP mọi nơi, câu hỏi, màn hình confirm cx là class, obj 
            // câu trả lời cx là object, class luôn
            // màn hình hỏi đáp có màu sắc, dàn nút bấm yes, no, cancel, ok, cx là clss, obj luôn
            MessageBoxResult answer = MessageBox.Show("Are you sure", "Confirm?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //Application.Current.Shutdown();

            if(answer == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        private void ChangeLabellButton_Click(object sender, RoutedEventArgs e)
        {
            // đổi nhãn/ chữ trên nút bấm của thg nút bấm ShowDetail - obj đặt tên theo Prob
            ShowDetailButton.Content = "Đổi tên"; 
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            // chuẩn bị list student, đưa cho grid là xong
            List<Student> bag = new();
            bag.Add(new Student { Id = "SE1", Name = "An Nguyễn", Yob = 2004, Gpa = 9.5 });
            bag.Add(new Student { Id = "SE2", Name = "Bình Lê", Yob = 2004, Gpa = 9.2 });
            bag.Add(new Student { Id = "SE3", Name = "Cường Võ", Yob = 2004, Gpa = 9.1 });
            bag.Add(new Student { Id = "SE4", Name = "Dũng Phạm", Yob = 2004, Gpa = 9.9 });

            // đưa nguyên cái túi cho lưới nó fill
            StudentListDataGrid.ItemsSource = bag;
        }
    }
}