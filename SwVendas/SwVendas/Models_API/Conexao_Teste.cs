using System;
using System.Collections.Generic;
using System.Text;

namespace SwVendas.Models_API
{
    public class Conexao_Teste
    {
        public string value { get; set; }

        public static implicit operator Conexao_Teste(List<Conexao_Teste> v)
        {
            throw new NotImplementedException();
        }
    }
}
