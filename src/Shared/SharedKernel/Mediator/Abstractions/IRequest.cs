namespace SharedKernel.Mediator.Abstractions;

public interface IRequest { }
public interface IRequest<out TResponse> { }