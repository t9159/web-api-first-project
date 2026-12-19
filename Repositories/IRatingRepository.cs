using System;
using System.Collections.Generic;
using System.Text;
using Entities;

namespace Repositories
{
    public interface IRatingRepository
    {
        public int AddRating(Rating rating);
    }
}
