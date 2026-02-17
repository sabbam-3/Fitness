using Fitness.Api.Abstractions.Results;
using MediatR;

namespace Fitness.Api.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;