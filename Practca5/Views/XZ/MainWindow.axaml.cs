using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Practca5.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var roles = App.DbContext.Roles.ToList();
            var logins = App.DbContext.Logins.ToList();
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {

            var next = new Window1();
            next.Show();
            this.Close();
        }

        private async void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            string? loginFromTb = LoginTb.Text;
            string? passwordFromTb = PasswordTb?.Text;

            if (string.IsNullOrWhiteSpace(loginFromTb) || string.IsNullOrWhiteSpace(passwordFromTb))
            {
                ErrorTb.Text = "Заполните все поля";
                return;
            }


            loginFromTb = loginFromTb.Trim();
            passwordFromTb = passwordFromTb.Trim();

            var login = await App.DbContext.Logins
                .Include(x => x.User)
                    .ThenInclude(y => y.Role)
                .FirstOrDefaultAsync(x => x.Login1 == loginFromTb.Trim());

            if (login == null)
            {
                ErrorTb.Text = "Ошибка! Пользователь не найден";
                return;
            }
            string Password = login.Password.Trim();
            if (Password != passwordFromTb)
            {
                ErrorTb.Text = "Неверный логин или пароль";
                return;
            }
            else
            {
                string roleName = login?.User?.Role?.NameRole;
                if (string.IsNullOrWhiteSpace(roleName))
                {
                    ErrorTb.Text = "You has been banned";
                }
                else
                {
                    Session.CurrentLogin = login;
                    Window nextwindow = roleName.Trim() switch
                    {
                        "Admin" => new AdminWindow(),
                        "Пользоват" => new UsersWindow(),
                        "Модератор" => new ManagerWindow()
                       
                    };

                    nextwindow.Show();
                    this.Close();
                }

            }
        }

        private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Window regWin = new reg();
            regWin.Show();
        }
    }
}