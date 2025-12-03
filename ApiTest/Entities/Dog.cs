using ApiTest.Interfaces;

namespace ApiTest.Entities;

public sealed class Dog(string name, string description) : Pet(name, description);
