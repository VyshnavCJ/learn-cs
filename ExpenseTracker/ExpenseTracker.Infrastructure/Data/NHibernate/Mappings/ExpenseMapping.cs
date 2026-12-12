using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using NHibernate.Cfg.MappingSchema;
using NHibernate.Mapping.ByCode;
using NHibernate.Type;

namespace ExpenseTracker.Infrastructure.Data.NHibernate.Mappings;

internal static class ExpenseMapping
{
    public static HbmMapping Create(string? schema)
    {
        var mapper = new ModelMapper();
        mapper.Class<Expense>(map =>
        {
            map.Lazy(false);
            map.Table("Expenses");
            if (!string.IsNullOrEmpty(schema))
            {
                map.Schema(schema);
            }

            map.Id(
                expense => expense.Id,
                id =>
                {
                    id.Column("Id");
                    id.Generator(Generators.Identity);
                }
            );
            map.Property(expense => expense.Description, property => property.NotNullable(true));
            map.Property(
                expense => expense.Amount,
                property =>
                {
                    property.Precision(18);
                    property.Scale(2);
                    property.NotNullable(true);
                }
            );
            map.Property(
                expense => expense.Category,
                property =>
                {
                    property.Type<EnumStringType<ExpenseCategory>>();
                    property.NotNullable(true);
                }
            );
            map.Property(
                expense => expense.Currency,
                property =>
                {
                    property.Length(10);
                    property.NotNullable(true);
                }
            );
            map.Property(expense => expense.ExpenseDate, property => property.NotNullable(true));
            map.Property(expense => expense.CreatedAt, property => property.NotNullable(true));
            map.Property(expense => expense.UpdatedAt);
        });

        return mapper.CompileMappingForAllExplicitlyAddedEntities();
    }
}
