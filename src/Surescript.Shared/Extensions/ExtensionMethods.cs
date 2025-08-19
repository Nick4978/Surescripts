using Microsoft.EntityFrameworkCore.Infrastructure;
using System;

namespace Surescript.Shared.Extensions
{
    public static class EfProviderExtensions
    {
        public static bool IsSqlite(this DatabaseFacade db) =>
            db.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;

        public static bool IsSQLServer(this DatabaseFacade db) =>
            db.ProviderName?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) == true;

        public static bool IsInMemory(this DatabaseFacade db) =>
            db.ProviderName?.Contains("InMemory", StringComparison.OrdinalIgnoreCase) == true;
    }
}