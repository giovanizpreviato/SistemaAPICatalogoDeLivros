using BibliotecaAPI.Domains;
using BibliotecaAPI.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Services
{
    public class LivroService
    {
        private readonly ILivroRepository _repository;

        public LivroService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public List<Livro> Listar()
        {
            return _repository.Listar();
        }

        public Livro? BuscarPorId(int id)
        {
            return _repository.BuscarPorID(id);
        }

        public Livro Adicionar(Livro livro)
        {
            if (string.IsNullOrWhiteSpace(livro.Titulo))
            {
                throw new Exception("O titulo é obrigatório");
            }

            if (string.IsNullOrWhiteSpace(livro.Autor))
            {
                throw new Exception("O autor é obrigatório");
            }

            if (livro.AnoPublicacao <= 0)
            {
                throw new Exception("O ano de publicação é inválido");
            }

            return _repository.Adicionar(livro);
        }

        public bool Atualizar(int id, Livro livro)
        {
            if (string.IsNullOrWhiteSpace(livro.Titulo))
            {
                throw new Exception("O titulo é obrigatório");
            }

            if (string.IsNullOrWhiteSpace(livro.Autor))
            {
                throw new Exception("O autor é obrigatório");
            }

            if (livro.AnoPublicacao <= 0)
            {
                throw new Exception("O ano de publicação é inválido");
            }

            return _repository.Atualizar(id, livro);
        }

        public bool Remover(int id)
        {
            return _repository.Remover(id);
        }
    }
}
