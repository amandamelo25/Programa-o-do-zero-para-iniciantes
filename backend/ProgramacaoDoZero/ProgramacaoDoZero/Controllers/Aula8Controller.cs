using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]

    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]

        public string OlaMundo()
        {

            var mensagem = "Olá mundo via API";

            return mensagem;
        }

        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string OlaMundoPersonalizado(string nome)
        {

            var mensagem = "Olá mundo via API " + nome;

            return mensagem;
        }

        [Route("somar")]
        [HttpGet]
        public string Somar(int valor1, int valor2)
        {

            var soma = valor1 + valor2;

            var mensagem = "A soma é " + soma;

            return mensagem;
        }

        [HttpGet]
        [Route("media")]
        public IActionResult Media(decimal numero1, decimal numero2)
        {

            var media = (numero1 + numero2) / 2;

            var mensagem = "A soma é " + media;

            return Ok(media);
        }

       
           
    }
}

