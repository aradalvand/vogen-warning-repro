using Vogen;

[assembly: VogenDefaults(
	conversions: Conversions.Default, // TODO: Remove the `Bson` conversion + the MongoDB reference from the project when https://github.com/SteveDunn/Vogen/issues/651 is implemented.
	toPrimitiveCasting: CastOperator.Implicit,
	primitiveEqualityGeneration: PrimitiveEqualityGeneration.Omit,
	customizations: Customizations.ManuallyRegisterBsonSerializers
)]
