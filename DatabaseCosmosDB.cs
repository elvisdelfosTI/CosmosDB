using Microsoft.Azure.Cosmos;

public class DatabaseCosmosDB
{
    private readonly CosmosClient cosmosClient;

    public DatabaseCosmosDB(CosmosClient c)
    {
        cosmosClient = c;
    }
    public async Task Handle(string databaseId)
    {
        try
        {
            // Crear base de datos si no existe
            await CreateDB(databaseId);

            // Mostrar bd 
            Database response = cosmosClient.GetDatabase(databaseId);
            Console.WriteLine($"✅ La base de datos '{databaseId}' se ha encontrado con exito");

            // Elimnar bd 
            await response.DeleteAsync();
            Console.WriteLine($"✅ La base de datos '{databaseId}' ha sido eliminada.");
        }
        catch (CosmosException ex)
        {
            Console.WriteLine($"❌ Error en cosmosdb la base de datos: {ex.Message}");
        }

    }
    public async Task CreateDB(string databaseId)
    {
        try
        {
            Database database = await cosmosClient.CreateDatabaseIfNotExistsAsync(
                id: databaseId
            );
            Console.WriteLine($"✅ La base de datos '{databaseId}' se ha creado con exito.");

        } catch (CosmosException ex) {
    
            Console.WriteLine($"❌ Error en cosmosdb la base de datos: {ex.Message}");
        }  

    }
}