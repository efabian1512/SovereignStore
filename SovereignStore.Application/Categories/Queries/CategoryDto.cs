using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Categories.Queries;

public record CategoryDto(Guid Id, string Name, string? Description);
