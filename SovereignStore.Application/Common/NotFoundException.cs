using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Common
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string name, object key) : base($"Entity \"{name}\" ({key}) was not found.")
        {

        }
    }
}
