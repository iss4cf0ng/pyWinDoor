using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pyWinSrv
{
    /// <summary>
    /// Customized easy C2 protocol
    /// </summary>
    internal sealed class clsEZProtocol
    {
        public const int HEADER_SIZE = 6; // 6 bytes, Command (1) + Parameter (1) + DataLength (4)
        public const int MAX_PAYLOAD_SIZE = 10 * 1024 * 1024; // Maximum; 10 MB

        public byte Command { get; }
        public byte Parameter { get; }
        public int DataLength { get; }
        public byte[] Payload { get; }

        public clsEZProtocol(byte command, byte parameter, byte[]? payload)
        {
            byte[] safePayload = payload ?? Array.Empty<byte>();
            if (safePayload.Length > MAX_PAYLOAD_SIZE)
                throw new ArgumentOutOfRangeException(nameof(payload), "Payload exceeds maximum allowed size.");

            Command = command;
            Parameter = parameter;
            DataLength = safePayload.Length;
            Payload = safePayload;
        }

        public clsEZProtocol(int command, int parameter, byte[]? payload)
            : this(checked((byte)command), checked((byte)parameter), payload)
        {
            // do nothing
        }

        public (int nCommand, int nParameter, int nLength) GetHeader()
            => (Command, Parameter, DataLength);

        public (byte Command, byte Parameter, int DataLength, byte[] abPayload) GetMessage()
            => (Command, Parameter, Payload.Length, Payload);

        /// <summary>
        /// Serialization：[Command:1][Parameter:1][DataLength:4][Payload:N]
        /// </summary>
        public byte[] GetBytes()
        {
            byte[] buffer = new byte[HEADER_SIZE + Payload.Length];
            buffer[0] = Command;
            buffer[1] = Parameter;
            BitConverter.GetBytes(DataLength).CopyTo(buffer, 2); // Little-endian and BinaryReader.ReadInt32 are matched
            Payload.CopyTo(buffer, HEADER_SIZE);

            return buffer;
        }

        /// <summary>
        /// Parse buffer into clsEZProtocol object
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="packet"></param>
        /// <param name="consumedBytes"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDataException"></exception>
        public static bool TryParse(ReadOnlySpan<byte> buffer, out clsEZProtocol? packet, out int consumedBytes)
        {
            packet = null;
            consumedBytes = 0;

            if (buffer.Length < HEADER_SIZE)
                return false;

            byte command = buffer[0];
            byte parameter = buffer[1];
            int dataLength = BitConverter.ToInt32(buffer.Slice(2, 4));

            if (dataLength < 0 || dataLength > MAX_PAYLOAD_SIZE)
                throw new InvalidDataException($"Invalid protocol DataLength: {dataLength}");

            int totalPacketSize = HEADER_SIZE + dataLength;
            if (buffer.Length < totalPacketSize)
                return false;

            byte[] payload = dataLength == 0
                ? Array.Empty<byte>()
                : buffer.Slice(HEADER_SIZE, dataLength).ToArray();

            packet = new clsEZProtocol(command, parameter, payload);
            consumedBytes = totalPacketSize;

            return true;
        }
    }
}
