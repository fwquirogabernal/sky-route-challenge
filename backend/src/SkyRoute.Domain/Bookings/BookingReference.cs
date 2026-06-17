using System.Security.Cryptography;

namespace SkyRoute.Domain.Bookings;

/// <summary>
/// A booking reference code in the form "SR-XXXXXX" using an unambiguous alphabet
/// (no 0/O/1/I) so it is easy to read aloud and type.
/// </summary>
public readonly record struct BookingReference(string Value)
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int CodeLength = 6;

    public static BookingReference New()
    {
        Span<char> code = stackalloc char[CodeLength];
        for (var i = 0; i < CodeLength; i++)
            code[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];

        return new BookingReference($"SR-{new string(code)}");
    }

    public override string ToString() => Value;
}
