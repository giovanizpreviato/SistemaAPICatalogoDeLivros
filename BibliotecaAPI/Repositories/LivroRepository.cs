using System.Text.Json;
using BibliotecaAPI.Domains;
using BibliotecaAPI.Interfaces;

namespace BibliotecaAPI.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        // Caminho do arquivo onde os livros serão salvos
        private readonly string _caminhoArquivo = "Dados/Livros.json";

        // Implementando método para listar todos os livros cadastrados
        public List<Livro> Listar()
        {
            // Usams try/catch nesse método pois estamos trabalhando com arquivos.
            // E operações realizadas com arquivos podem dar erros por vários motivos 
            try
            {
                // Verificar se o arquivo ainda não existe
                if(!File.Exists(_caminhoArquivo))
                {
                    return new List<Livro>();
                }

                // Se o arquivo existir, vamos ler o conteúdo do JSON
                string json = File.ReadAllText(_caminhoArquivo);

                // Converter o json para uma lista de livros
                // Se caso a conversão der null, retorna uma lista vazia
                return JsonSerializer.Deserialize<List<Livro>>(json)
                            ?? new List<Livro>();
            }
            catch
            {
                // Se der qualquer outro erro na leitura, retorna lista vazia
                return new List<Livro>();
            }
        }

        public Livro? BuscarPorID(int id)
        {
            Livro? livro = Listar().FirstOrDefault(livro => livro.Id == id);

            return livro;
        }

        // Método privado -> usado somente dentro de Repository
        // Esse método salva a lista de livros no arquivo JSON
        private void Salvar(List<Livro> livros)
        {
            // Cria a Pasta "Dados" caso ela não exista
            Directory.CreateDirectory("Dados");

            // Converte a lista de livros para JSON
            string json = JsonSerializer.Serialize(livros, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            // Executar o JSON no arquivo
            File.WriteAllText(_caminhoArquivo, json);
        }

        public Livro Adicionar(Livro livro)
        {
            // Carrega a lista atual de livros
            List<Livro> livros = Listar();

            // Gera ids automaticamnete
            // Se já houver livros, pega o maior Id e soma 1
            // Se não houver livros, começa com Id 1
            // Função Any() -> valida se existe algo e retorna true/falso
            livro.Id = livros.Any() ? livros.Max(livro => livro.Id) + 1 : 1;

            livros.Add(livro);
            Salvar(livros);

            return livro;
        }

        public bool Atualizar(int id, Livro livroAtualizado)
        {
            // Carregar a lista atual de livros
            List<Livro> livros = Listar();

            // Busca o livro que possui o id informado
            Livro? livro = livros.FirstOrDefault(l => l.Id == id);

            // Se não encontrar o livro, retorna falso
            if(livro == null)
            {
                return false;
            }

            // Atualiza os dados do livro encontrado
            livro.Titulo = livroAtualizado.Titulo;
            livro.Autor = livroAtualizado.Autor;
            livro.AnoPublicacao = livroAtualizado.AnoPublicacao;
            livro.Disponivel = livroAtualizado.Disponivel;

            // Salvar as alterações
            Salvar(livros);

            // Retorna true indicando que atualizou com sucesso
            return true;

        }

        public bool Remover(int id)
        {
            List<Livro> livros = Listar();

            Livro livro = livros.FirstOrDefault(l => l.Id == id);

            if(livro == null)
            {
                return false;
            }

            // Se encontrar o livro, remova ele da lista
            livros.Remove(livro);

            Salvar(livros);

            return true;
        }
    }
}
