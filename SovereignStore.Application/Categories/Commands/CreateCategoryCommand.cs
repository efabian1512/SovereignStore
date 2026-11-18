using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace SovereignStore.Application.Categories.Commands;

public record CreateCategoryCommand(string Name, string? Description) : IRequest<Guid>;

