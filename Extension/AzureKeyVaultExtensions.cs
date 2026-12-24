using Azure.Identity;
using System.Text;

namespace eShopWebApplication.Extension
{
    public static class AzureKeyVaultExtensions
    {
        public static WebApplicationBuilder AddAzureKeyVaultConfiguration(this WebApplicationBuilder builder)
        {
            var configuration = builder.Configuration;
            string vaultUrl = configuration["AzureKeyVault:VaultUrl"]!;
            string tenantId = configuration["AzureKeyVault:TenantId"]!;
            string clientId = configuration["AzureKeyVault:ClientId"]!;
            string clientSecret = configuration["AzureKeyVault:ClientSecret"]!;

            var credential = new ClientSecretCredential(tenantId,clientId,clientSecret);

            configuration.AddAzureKeyVault(new Uri(vaultUrl), credential);

            var jwtJson = configuration["JWTConfiguration"]!;

            builder.Configuration.AddJsonStream(
                new MemoryStream(Encoding.UTF8.GetBytes(jwtJson))
            );

            return builder;
        }
    }
}
