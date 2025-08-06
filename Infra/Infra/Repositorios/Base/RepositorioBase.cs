using Domain.Interfaces.Base;
using Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios.Base
{
    public class RepositorioBase<TEntidade> : IRepositorioBase<TEntidade>
        where TEntidade : class
    {
        private readonly RhHelperContext _context;
        internal readonly DbSet<TEntidade> DbSet;

        internal RepositorioBase(RhHelperContext context)
        {
            _context = context;
            DbSet = _context.Set<TEntidade>();
        }

        public TEntidade? ObterPorId(int id)
        {
            return DbSet.Find(id);
        }

        public IEnumerable<TEntidade> ObterTodos()
        {
            return DbSet.ToList();
        }

        public void Adicionar(TEntidade entidade)
        {
            DbSet.Add(entidade);
        }

        public void Remover(TEntidade entidade)
        {
            var a = DbSet.Remove(entidade);
        }

        public bool Salvar()
        {
            return _context.SaveChanges() > 0;
        }

        public void Atualizar(TEntidade entidade)
        {
            DbSet.Update(entidade);
        }
    }
}
