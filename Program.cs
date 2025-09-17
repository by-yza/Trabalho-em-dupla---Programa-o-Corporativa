// // See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

using trabalho.Model;

var lofiGirl = new Canal
{
      Id = Guid.NewGuid(),
      Nome = "Lofi Girl"
};

var usuario1 = new Usuario
{
      Id = Guid.NewGuid(),
      Nome = "Usuário 1"
};

var musica = new Video
{
      Id = Guid.NewGuid(),
      Nome = "Música",
      Canal = lofiGirl
};

usuario1.Inscricoes.Add(lofiGirl);
lofiGirl.Videos.Add(musica);
lofiGirl.Inscritos.Add(usuario1);
musica.Curtir();
 musica.Descurtir();

Console.WriteLine(musica);
Console.WriteLine(lofiGirl.Inscritos[0].Nome);
