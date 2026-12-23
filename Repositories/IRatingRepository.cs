using System;
using System.Collections.Generic;
using System.Text;
using Entities;

namespace Repositories
{
    public interface IRatingRepository
    {
        //The assignment asks all functions to use async/await: return Task<int> instead of int
        public int AddRating(Rating rating);
    }
}
