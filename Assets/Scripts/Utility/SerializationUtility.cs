using System;
using System.Buffers.Binary;
using System.Text;
using UnityEngine;

public class SerializationUtility
{
    public static void WriteInt64(Int64 value, ref byte[] buffer, ref int offset)
    {
        BinaryPrimitives.WriteInt64LittleEndian(buffer.AsSpan(offset), value);
        offset += sizeof(Int64);
    }
    public static void WriteInt32(Int32 value, ref byte[] buffer, ref int offset)
    {
        BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(offset), value);
        offset += sizeof(Int32);
    }
    public static void WriteInt16(Int16 value, ref byte[] buffer, ref int offset)
    {
        BinaryPrimitives.WriteInt16LittleEndian(buffer.AsSpan(offset), value);
        offset += sizeof(Int16);
    }
    public static void WriteUint64(UInt64 value, ref byte[] buffer, ref int offset)
    {
        BinaryPrimitives.WriteUInt64LittleEndian(buffer.AsSpan(offset), value);
        offset += sizeof(UInt64);
    }
    public static void WriteUint32(UInt32 value, ref byte[] buffer, ref int offset)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(offset), value);
        offset += sizeof(Int32);
    }
    public static void WriteUint16(UInt16 value, ref byte[] buffer, ref int offset)
    {
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(offset), value);
        offset += sizeof(UInt16);
    }
    public static void WriteBool(bool value, ref byte[] buffer, ref int offset)
    {
        buffer[offset++] = value ? (byte)1 : (byte)0;
    }
    public static void WriteByte(byte value, ref byte[] buffer, ref int offset)
    {
        buffer[offset++] = value;
    }
    public static void WriteFloat64(double value, ref byte[] buffer, ref int offset)
    {
        BitConverter.TryWriteBytes(buffer.AsSpan(offset), value);
        offset += sizeof(double);
    }
    public static void WriteFloat32(float value, ref byte[] buffer, ref int offset)
    {
        BitConverter.TryWriteBytes(buffer.AsSpan(offset), value);
        offset += sizeof(float);
    }
    public static void WriteVector3(Vector3 value, ref byte[] buffer, ref int offset)
    {
        WriteFloat32(value.x, ref buffer, ref offset);
        WriteFloat32(value.y, ref buffer, ref offset);
        WriteFloat32(value.z, ref buffer, ref offset);
    }
    public static void WriteQuaternion(Quaternion value, ref byte[] buffer, ref int offset)
    {
        WriteFloat32(value.x, ref buffer, ref offset);
        WriteFloat32(value.y, ref buffer, ref offset);
        WriteFloat32(value.z, ref buffer, ref offset);
        WriteFloat32(value.w, ref buffer, ref offset);
    }
    public static void WriteStringNullTerminated(string value, ref byte[] buffer, ref int offset)
    {
        WriteInt32(value.Length, ref buffer, ref offset);
        Encoding.UTF8.GetBytes(value, 0, value.Length, buffer, offset);
        offset += value.Length;
    }

    public static Int64 ReadInt64(ref byte[] buffer, ref int offset)
    {
        Int64 value = BinaryPrimitives.ReadInt64LittleEndian(buffer.AsSpan(offset));
        offset += sizeof(Int64);
        return value;
    }
    public static Int32 ReadInt32(ref byte[] buffer, ref int offset)
    {
        Int32 value = BinaryPrimitives.ReadInt32LittleEndian(buffer.AsSpan(offset));
        offset += sizeof(Int32);
        return value;
    }
    public static Int16 ReadInt16(ref byte[] buffer, ref int offset)
    {
        Int16 value = BinaryPrimitives.ReadInt16LittleEndian(buffer.AsSpan(offset));
        offset += sizeof(Int16);
        return value;
    }
    public static UInt64 ReadUint64(ref byte[] buffer, ref int offset)
    {
        UInt64 value = BinaryPrimitives.ReadUInt64LittleEndian(buffer.AsSpan(offset));
        offset += sizeof(UInt64);
        return value;
    }
    public static UInt32 ReadUint32(ref byte[] buffer, ref int offset)
    {
        UInt32 value = BinaryPrimitives.ReadUInt32LittleEndian(buffer.AsSpan(offset));
        offset += sizeof(UInt32);
        return value;
    }
    public static UInt16 ReadUint16(ref byte[] buffer, ref int offset)
    {
        UInt16 value = BinaryPrimitives.ReadUInt16LittleEndian(buffer.AsSpan(offset));
        offset += sizeof(UInt16);
        return value;
    }
    public static bool ReadBool(ref byte[] buffer, ref int offset)
    {
        return buffer[offset++] == 1;
    }
    public static byte ReadByte(ref byte[] buffer, ref int offset)
    {
        return buffer[offset++];
    }
    public static float ReadFloat32(ref byte[] buffer, ref int offset)
    {
        float value = BitConverter.ToSingle(buffer.AsSpan(offset));
        offset += sizeof(float);
        return value;
    }
    public static double ReadFloat64(ref byte[] buffer, ref int offset)
    {
        double value = BitConverter.ToSingle(buffer.AsSpan(offset));
        offset += sizeof(double);
        return value;
    }
    public static Vector3 ReadVector3(ref byte[] buffer, ref int offset)
    {
        return new Vector3(ReadFloat32(ref buffer, ref offset),
                           ReadFloat32(ref buffer, ref offset),
                           ReadFloat32(ref buffer, ref offset));
    }
    public static Quaternion ReadQuaternion(ref byte[] buffer, ref int offset)
    {
        return new Quaternion(ReadFloat32(ref buffer, ref offset),
                              ReadFloat32(ref buffer, ref offset),
                              ReadFloat32(ref buffer, ref offset),
                              ReadFloat32(ref buffer, ref offset));
    }

    public static string ReadString(ref byte[] buffer, ref int offset)
    {
        int len = ReadInt32(ref buffer, ref offset);
        string value = Encoding.UTF8.GetString(buffer, offset, len);
        offset += len;
        return value;
    }
}