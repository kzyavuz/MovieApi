using Microsoft.EntityFrameworkCore;
using MoviApi.Domain.Entities.Enum;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands;
using MovieApi.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers
{
    public class RemoveMovieCommandHandler
    {
        private readonly MovieContext _context;
        public RemoveMovieCommandHandler(MovieContext context)
        {
            _context = context;
        }
        public async Task Handle(RemoveMovieCommand command)
        {
            var value = await _context.Movies.FirstOrDefaultAsync(x=>x.Status != DataStatus.Deleted && x.Id == command.Id);
            if (value != null)
            {
                value.DeletedAt = DateTime.Now;
                value.Status = DataStatus.Deleted;

                await _context.SaveChangesAsync();
            }
        }
    }
}
