using System;

namespace TheSingularityWorkshop.FSM_API
{
    /// <summary>
    /// Identifies one string-backed FSM definition by its definition name and processing group.
    /// </summary>
    /// <remarks>
    /// This is a runtime-local diagnostic identity. Equality uses ordinal, case-sensitive comparison for both values.
    /// It is not a persistent, serialized, or wire identity; use an application-owned stable identifier for storage or cross-process references.
    /// </remarks>
    public readonly struct FSMDefinitionIdentity : IEquatable<FSMDefinitionIdentity>
    {
        /// <summary>
        /// Creates an identity for a named definition in a processing group.
        /// </summary>
        /// <param name="name">The definition name.</param>
        /// <param name="processingGroup">The processing group containing the definition.</param>
        /// <exception cref="ArgumentException">Thrown when either value is null, empty, or whitespace.</exception>
        public FSMDefinitionIdentity(string name, string processingGroup)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("A definition name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(processingGroup))
                throw new ArgumentException("A processing group is required.", nameof(processingGroup));

            Name = name;
            ProcessingGroup = processingGroup;
        }

        /// <summary>Gets the FSM definition name.</summary>
        public string Name { get; }

        /// <summary>Gets the processing group containing the definition.</summary>
        public string ProcessingGroup { get; }

        /// <inheritdoc />
        public bool Equals(FSMDefinitionIdentity other)
        {
            return StringComparer.Ordinal.Equals(Name, other.Name)
                && StringComparer.Ordinal.Equals(ProcessingGroup, other.ProcessingGroup);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is FSMDefinitionIdentity other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                var nameHash = StringComparer.Ordinal.GetHashCode(Name ?? string.Empty);
                var groupHash = StringComparer.Ordinal.GetHashCode(ProcessingGroup ?? string.Empty);
                return (nameHash * 397) ^ groupHash;
            }
        }

        /// <summary>Returns a display label in processing-group/name order.</summary>
        public override string ToString()
        {
            return $"{ProcessingGroup}/{Name}";
        }

        /// <summary>Compares two definition identities for equality.</summary>
        public static bool operator ==(FSMDefinitionIdentity left, FSMDefinitionIdentity right)
        {
            return left.Equals(right);
        }

        /// <summary>Compares two definition identities for inequality.</summary>
        public static bool operator !=(FSMDefinitionIdentity left, FSMDefinitionIdentity right)
        {
            return !left.Equals(right);
        }
    }
}
