using ConsumeAPI;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsumeAPI.Crud<User>.EndPoint = "https://webapplication1-cy9n.onrender.com/api/Users";
            ConsumeAPI.Crud<WeatherForecast>.EndPoint = "https://webapplication1-cy9n.onrender.com/WeatherForecast";

            var usuarios = ConsumeAPI.Crud<User>.GetAll();
            foreach (var u in usuarios)
            {
                Console.WriteLine($"{u.Id} - {u.Name} - {u.Email}");
            }

            var sara = ConsumeAPI.Crud<User>.GetById("9");
            Console.WriteLine($"{sara.Name} tiene el email {sara.Email}");

            var nuevoUsuario = ConsumeAPI.Crud<User>.Post(new User {
                Name = "Erika Velez",
                Email = "erika@hotmail.com"
            });

            nuevoUsuario.Name = "Erikita Velez";
            var usuarioModificado = ConsumeAPI.Crud<User>.Put(
                    nuevoUsuario.Id.ToString(), 
                    nuevoUsuario
            );

            Console.WriteLine($"nuevo id del usuario {nuevoUsuario.Name} es {nuevoUsuario.Id}");
            Console.WriteLine($"usuario modificado {usuarioModificado.Name}");

            //ConsumeAPI.Crud<User>.Delete("14");
            //Console.WriteLine("usuario borrado");


            var temperaturas = ConsumeAPI.Crud<WeatherForecast>.GetAll();
            foreach (var t in temperaturas)
            {
                Console.WriteLine($"{t.Date} - {t.TemperatureC} - {t.TemperatureF} - {t.Summary}");
            }
        }
    }
}
