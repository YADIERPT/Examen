using System.Collections.Generic;
using System.Threading.Tasks;
using Domain;

namespace Application.Interfaces;

public interface IRestauranteRepository
{
    Task<int> CreateAsync(Restaurante restaurante);
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<Restaurante?> GetByIdAsync(int id);
}

public interface IPlatilloRepository
{
    Task<int> CreateAsync(Platillo platillo);
    Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId);
    Task<Platillo?> GetByIdAsync(int id);
}

public interface IPedidoRepository
{
    Task<int> CreateWithDetailsAsync(Pedido pedido);
    Task<IEnumerable<Pedido>> GetByUserIdAsync(int userId);
}
