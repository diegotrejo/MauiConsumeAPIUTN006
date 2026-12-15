using ConsumeAPI;

namespace MauiConsumeAPIUTN006
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            Crud<User>.EndPoint = "https://webapplication1-cy9n.onrender.com/api/Users";
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevo = ConsumeAPI.Crud<User>.Post(new User
                {
                    Name = txtName.Text,
                    Email = txtEmail.Text
                });

                txtId.Text = nuevo.Id.ToString();

                DisplayAlertAsync("Correcto", "Usuario creado Ok", "Continuar");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", ex.Message, "Continuar");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                var usuario = ConsumeAPI.Crud<User>.GetById(txtId.Text);
                txtName.Text = usuario.Name;
                txtEmail.Text = usuario.Email;
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", ex.Message, "Continuar");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                Crud<User>.Put(
                    txtId.Text,
                    new User
                    {
                        Name = txtName.Text,
                        Email = txtEmail.Text
                    }
                );

                DisplayAlertAsync("Correcto", "Usuario modificado Ok", "Continuar");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", ex.Message, "Continuar");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                Crud<User>.Delete(txtId.Text);
                txtId.Text = "";
                txtName.Text = "";
                txtEmail.Text = "";

                DisplayAlertAsync("Correcto", "Usuario borrado Ok", "Continuar");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", ex.Message, "Continuar");
            }
        }
    }
}
