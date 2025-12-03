namespace AnyDBRepository.Infrastructure.Exceptions;

public class AnyDBRepositoryCrudException(string operation, Exception? innerException = null) 
	: Exception($"There was a problem while trying to {operation} your collection", innerException);
