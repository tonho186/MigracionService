using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigracionService.Services
{
    public class ConfiguracionMigrator
    {
        private readonly ConfiguracionRepository _repo;
        private readonly SerializationStrategyFactory _factory;

        public ConfiguracionMigrator(
            ConfiguracionRepository repo,
            SerializationStrategyFactory factory)
        {
            _repo = repo;
            _factory = factory;
        }

        public async Task<object> LeerYActualizar(int id)
        {
            var entity = await _repo.ObtenerPorIdAsync(id);
            if (entity == null) return null;

            var strategy = _factory.DetectStrategy(entity.DatosSerializados, entity.TipoSerializacion);

            var objeto = strategy.Deserialize(entity.DatosSerializados);

            entity.DatosSerializados = new JsonSerializationStrategy().Serialize(objeto);
            entity.TipoSerializacion = "JSON";
            entity.VersionMigracion += 1;

            await _repo.ActualizarAsync(entity);

            return objeto;
        }
    }
}
