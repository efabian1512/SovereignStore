using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Queries;

public record CategoryDto(Guid Id, string Name, string? Description);
