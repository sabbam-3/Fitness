using Fitness.Api.Abstractions.Results;
using MediatR;

namespace Fitness.Api.Abstractions.Messaging;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;