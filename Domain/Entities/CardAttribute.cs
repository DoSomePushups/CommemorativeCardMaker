using System;
using System.Collections.Generic;
using System.Text;

namespace Domain;

public abstract class CardAttribute(AttributeId? id = null)
    : Entity<AttributeId>(id ?? new(Guid.NewGuid()))
{
    public abstract string Kind { get; }
}

public abstract class CardAttribute<TValue>(TValue value, AttributeId? id = null)
    : CardAttribute(id)
{
    public TValue Value { get; private set; } = value;

    public void SetValue(TValue value) => Value = value;
}
