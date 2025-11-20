using CarrosApp.Models;

namespace CarrosApp.DAO
{
    public interface ICarroDAO
    {
        void Cadastrar(Carro carro);
        Carro BuscarPorModelo(string modelo);
    }
}
