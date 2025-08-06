using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.Base
{
    public interface IRepositorioBase<TEntidade> where TEntidade : class
    {
        TEntidade? ObterPorId(int id);
        IEnumerable<TEntidade> ObterTodos();
        void Adicionar(TEntidade entidade);
        void Remover(TEntidade entidade);
        void Atualizar(TEntidade entidade);
        bool Salvar();
    }
}
