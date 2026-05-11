using BibliotecaAPI.Domains;

namespace BibliotecaAPI.Interfaces
{
    public interface ILivroRepository
    {
        List<Livro> Listar();

        // A interrogação (?) significa que o método pode restaurar null
        // Esse método pode restaurar um Livro ou NADA
        Livro? BuscarPorID(int ID);

        Livro Adicionar(Livro livro);

        bool Atualizar(int id, Livro livro);

        bool Remover(int id);

    }
}
