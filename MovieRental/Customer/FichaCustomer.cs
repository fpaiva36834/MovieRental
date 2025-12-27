using MovieRental.Rental;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.Customer
{
    public class FichaCustomer : CustomerData
    {
        public IEnumerable<FichaRental> Rentals { get; private set; }

        public FichaCustomer()
            : this(0, string.Empty, null, null, null)
        { }

        public FichaCustomer(FichaCustomer c)
            : this(c.Id, c.Name, c.Name, c.Phone, c.Rentals)
        { }

        public FichaCustomer(int id, string name, string? email, string? phone, IEnumerable<FichaRental> rentals)
            : base(id, name, email, phone)
        {
            Rentals = rentals?.ToList() ?? new List<FichaRental>();
        }

        public CustomerDataEF ToEF()
        {
            return new CustomerDataEF(this);
        }

        /// <summary>
        /// Expression para projection de RentalDataEF para FichaRental.
        /// Usa-se em queries LINQ to Entities para gerar SQL otimizado.
        /// Exemplo de uso: _dbContext.Rentals.Select(FichaRental.ProjectionExpression)
        /// </summary>
        public static Expression<Func<CustomerDataEF, FichaCustomer>> ProjectionParcial =>
            x => new FichaCustomer
            (
                x.Id,
                x.Name,
                x.Email,
                x.Phone,
                null
            );
    }
}
