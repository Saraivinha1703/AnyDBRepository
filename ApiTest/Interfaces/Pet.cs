using AnyDBRepository.Infrastructure.Data;

namespace ApiTest.Interfaces;

public abstract class Pet(string name, string description) : BaseEntity<Guid>(Guid.NewGuid()), IPet
{
	public string Name { get; set; } = name;
	public string Description { get; set; } = description;
}
