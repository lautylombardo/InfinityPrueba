using cfotech.InfinityWizard.Infrastructure.Context;
using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using pfr.poc.Infrastructure.Repositories;

namespace pfr.poc.Infrastructure
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly AppDbContext _context;
        private TenantUserRepository? _tenantUserRepository;

        public TenantUser User { get; set; } = new TenantUser() { Email = "admin@cfotechlatam.com" };

        private readonly ILoggerFactory _loggerFactory;

		public UnitOfWork(AppDbContext context, 
            IGenericRepository<TenantUser> tenantUserRepository,
			ILoggerFactory loggerFactory)
        {
            _context = (AppDbContext) context;
            _tenantUserRepository = (TenantUserRepository) tenantUserRepository;
			_loggerFactory = loggerFactory;
		}

		public IGenericRepository<TenantUser> TenantUserRepository
        {
            get
            {
                if (this._tenantUserRepository == null)
                {
					var logger = _loggerFactory.CreateLogger<TenantUserRepository>();

					this._tenantUserRepository = new TenantUserRepository(_context, logger);
                }
                return _tenantUserRepository;
            }
        }

        public async System.Threading.Tasks.Task SaveChangesAsync()
        {
           await  _context.SaveChangesAsync();
        }

		private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
