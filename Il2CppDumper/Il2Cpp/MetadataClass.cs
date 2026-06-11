using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Il2CppDumper
{
    public class Il2CppSectionMetadata
    {
        public uint offset;
        public uint size;
        public uint count;
    }

    /// <summary> 全局元数据头 </summary>
    [StructLayout(LayoutKind.Auto, Pack = 4)]
    [SuppressMessage("ReSharper", "UnassignedField.Global")]
    public class Il2CppGlobalMetadataHeader
    {
        /// <summary> 元数据的校验和 </summary>
        public uint sanity;

        /// <summary> 元数据的版本 </summary>
        public int version;

        /// <summary> 托管代码的字符串数据偏移 </summary>
        [Version(Max = 35)]
        public uint stringLiteralOffset; // string data for managed code

        /// <summary> 托管代码的字符串数据大小 </summary>
        [Version(Max = 35)]
        public int stringLiteralSize;

        /// <summary> 元数据的字符串数据偏移 </summary>
        [Version(Max = 35)]
        public uint stringLiteralDataOffset;

        /// <summary> 元数据的字符串数据大小 </summary>
        [Version(Max = 35)]
        public int stringLiteralDataSize;

        /// <summary> 字符串偏移 </summary>
        [Version(Max = 35)]
        public uint stringOffset; // string data for metadata

        /// <summary> 字符串大小 </summary>
        [Version(Max = 35)]
        public int stringSize;

        /// <summary> 事件偏移 </summary>
        [Version(Max = 35)]
        public uint eventsOffset; // Il2CppEventDefinition

        /// <summary> 事件大小 </summary>
        [Version(Max = 35)]
        public int eventsSize;

        /// <summary> 属性偏移 </summary>
        [Version(Max = 35)]
        public uint propertiesOffset; // Il2CppPropertyDefinition

        /// <summary> 属性大小 </summary>
        [Version(Max = 35)]
        public int propertiesSize;

        /// <summary> 方法偏移 </summary>
        [Version(Max = 35)]
        public uint methodsOffset; // Il2CppMethodDefinition

        /// <summary> 方法大小 </summary>
        [Version(Max = 35)]
        public int methodsSize;

        /// <summary> 参数默认值偏移 </summary>
        [Version(Max = 35)]
        public uint parameterDefaultValuesOffset; // Il2CppParameterDefaultValue

        /// <summary> 参数默认值大小 </summary>
        [Version(Max = 35)]
        public int parameterDefaultValuesSize;

        /// <summary> 字段默认值偏移 </summary>
        [Version(Max = 35)]
        public uint fieldDefaultValuesOffset; // Il2CppFieldDefaultValue

        /// <summary> 字段默认值大小 </summary>
        [Version(Max = 35)]
        public int fieldDefaultValuesSize;

        /// <summary> 字段和参数默认值数据偏移 </summary>
        [Version(Max = 35)]
        public uint fieldAndParameterDefaultValueDataOffset; // uint8_t

        /// <summary> 字段和参数默认值数据大小 </summary>
        [Version(Max = 35)]
        public int fieldAndParameterDefaultValueDataSize;

        /// <summary> 字段腌制大小偏移 </summary>
        [Version(Max = 35)]
        public int fieldMarshaledSizesOffset; // Il2CppFieldMarshaledSize

        /// <summary> 字段腌制大小 </summary>
        [Version(Max = 35)]
        public int fieldMarshaledSizesSize;

        [Version(Max = 35)]
        public uint parametersOffset; // Il2CppParameterDefinition

        /// <summary> 参数偏移 </summary>
        [Version(Max = 35)]
        public int parametersSize;

        /// <summary> 字段偏移 </summary>
        [Version(Max = 35)]
        public uint fieldsOffset; // Il2CppFieldDefinition

        /// <summary> 字段大小 </summary>
        [Version(Max = 35)]
        public int fieldsSize;

        /// <summary> 通用参数偏移 </summary>
        [Version(Max = 35)]
        public uint genericParametersOffset; // Il2CppGenericParameter

        /// <summary> 通用参数大小 </summary>
        [Version(Max = 35)]
        public int genericParametersSize;

        /// <summary> 通用参数约束偏移 </summary>
        [Version(Max = 35)]
        public uint genericParameterConstraintsOffset; // TypeIndex

        /// <summary> 通用参数约束大小 </summary>
        [Version(Max = 35)]
        public int genericParameterConstraintsSize;

        /// <summary> 通用容器偏移 </summary>
        [Version(Max = 35)]
        public uint genericContainersOffset; // Il2CppGenericContainer

        /// <summary> 通用容器大小 </summary>
        [Version(Max = 35)]
        public int genericContainersSize;

        /// <summary> 嵌套类型偏移 </summary>
        [Version(Max = 35)]
        public uint nestedTypesOffset; // TypeDefinitionIndex

        /// <summary> 嵌套类型大小 </summary>
        [Version(Max = 35)]
        public int nestedTypesSize;

        /// <summary> 接口偏移 </summary>
        [Version(Max = 35)]
        public uint interfacesOffset; // TypeIndex

        /// <summary> 接口大小 </summary>
        [Version(Max = 35)]
        public int interfacesSize;

        /// <summary> 虚方法表方法偏移 </summary>
        [Version(Max = 35)]
        public uint vtableMethodsOffset; // EncodedMethodIndex

        /// <summary> 虚方法表方法大小 </summary>
        [Version(Max = 35)]
        public int vtableMethodsSize;

        /// <summary> 接口偏移偏移 </summary>
        [Version(Max = 35)]
        public int interfaceOffsetsOffset; // Il2CppInterfaceOffsetPair

        /// <summary> 接口偏移大小 </summary>
        [Version(Max = 35)]
        public int interfaceOffsetsSize;

        /// <summary> 类型定义偏移 </summary>
        [Version(Max = 35)]
        public uint typeDefinitionsOffset; // Il2CppTypeDefinition

        /// <summary> 类型定义大小 </summary>
        [Version(Max = 35)]
        public int typeDefinitionsSize;

        /// <summary> RGCTX条目偏移 </summary>
        [Version(Max = 24.1)]
        public uint rgctxEntriesOffset; // Il2CppRGCTXDefinition

        /// <summary> RGCTX条目数量 </summary>
        [Version(Max = 24.1)]
        public int rgctxEntriesCount;

        /// <summary> 图像偏移 </summary>
        [Version(Max = 35)]
        public uint imagesOffset; // Il2CppImageDefinition

        /// <summary> 图像大小 </summary>
        [Version(Max = 35)]
        public int imagesSize;

        /// <summary> 程序集偏移 </summary>
        [Version(Max = 35)]
        public uint assembliesOffset; // Il2CppAssemblyDefinition

        /// <summary> 程序集大小 </summary>
        [Version(Max = 35)]
        public int assembliesSize;

        /// <summary> 元数据使用列表偏移 </summary>
        [Version(Min = 19, Max = 24.5)]
        public uint metadataUsageListsOffset; // Il2CppMetadataUsageList

        /// <summary> 元数据使用列表数量 </summary>
        [Version(Min = 19, Max = 24.5)]
        public int metadataUsageListsCount;

        /// <summary> 元数据使用对偏移 </summary>
        [Version(Min = 19, Max = 24.5)]
        public uint metadataUsagePairsOffset; // Il2CppMetadataUsagePair

        /// <summary> 元数据使用对数量 </summary>
        [Version(Min = 19, Max = 24.5)]
        public int metadataUsagePairsCount;

        /// <summary> 字段引用偏移 </summary>
        [Version(Min = 19, Max = 35)]
        public uint fieldRefsOffset; // Il2CppFieldRef

        /// <summary> 字段引用大小 </summary>
        [Version(Min = 19, Max = 35)]
        public int fieldRefsSize;

        /// <summary> 引用的程序集偏移 </summary>
        [Version(Min = 20, Max = 35)]
        public int referencedAssembliesOffset; // int32_t

        /// <summary> 引用的程序集大小 </summary>
        [Version(Min = 20, Max = 35)]
        public int referencedAssembliesSize;

        /// <summary> 属性信息偏移 </summary>
        [Version(Min = 21, Max = 27.2)]
        public uint attributesInfoOffset; // Il2CppCustomAttributeTypeRange

        /// <summary> 属性信息数量 </summary>
        [Version(Min = 21, Max = 27.2)]
        public int attributesInfoCount;

        /// <summary> 属性类型偏移 </summary>
        [Version(Min = 21, Max = 27.2)]
        public uint attributeTypesOffset; // TypeIndex

        /// <summary> 属性类型数量 </summary>
        [Version(Min = 21, Max = 27.2)]
        public int attributeTypesCount;

        /// <summary> 属性数据偏移 </summary>
        [Version(Min = 29, Max = 35)]
        public uint attributeDataOffset;

        /// <summary> 属性数据大小 </summary>
        [Version(Min = 29, Max = 35)]
        public int attributeDataSize;

        /// <summary> 属性数据范围偏移 </summary>
        [Version(Min = 29, Max = 35)]
        public uint attributeDataRangeOffset;

        /// <summary> 属性数据范围大小 </summary>
        [Version(Min = 29, Max = 35)]
        public int attributeDataRangeSize;

        /// <summary> 未解析的虚拟调用参数类型偏移 </summary>
        [Version(Min = 22, Max = 35)]
        public int unresolvedVirtualCallParameterTypesOffset; // TypeIndex

        /// <summary> 未解析的虚拟调用参数类型大小 </summary>
        [Version(Min = 22, Max = 35)]
        public int unresolvedVirtualCallParameterTypesSize;

        /// <summary> 未解析的虚拟调用参数范围偏移 </summary>
        [Version(Min = 22, Max = 35)]
        public int unresolvedVirtualCallParameterRangesOffset; // Il2CppRange

        /// <summary> 未解析的虚拟调用参数范围大小 </summary>
        [Version(Min = 22, Max = 35)]
        public int unresolvedVirtualCallParameterRangesSize;

        /// <summary> Windows运行时类型名称偏移 </summary>
        [Version(Min = 23, Max = 35)]
        public int windowsRuntimeTypeNamesOffset; // Il2CppWindowsRuntimeTypeNamePair

        /// <summary> Windows运行时类型名称数量 </summary>
        [Version(Min = 23, Max = 35)]
        public int windowsRuntimeTypeNamesSize;

        /// <summary> Windows运行时字符串偏移 </summary>
        [Version(Min = 27, Max = 35)]
        public int windowsRuntimeStringsOffset; // const char*

        /// <summary> Windows运行时字符串数量 </summary>
        [Version(Min = 27, Max = 35)]
        public int windowsRuntimeStringsSize;

        /// <summary> 导出类型定义偏移 </summary>
        [Version(Min = 24, Max = 35)]
        public int exportedTypeDefinitionsOffset; // TypeDefinitionIndex

        [Version(Min = 24, Max = 35)]
        [Version(Min = 38)]
        public Il2CppSectionMetadata stringLiterals; // string data for managed code

        [Version(Min = 38)]
        public Il2CppSectionMetadata stringLiteralData;

        [Version(Min = 38)]
        public Il2CppSectionMetadata strings; // string data for metadata

        [Version(Min = 38)]
        public Il2CppSectionMetadata events; // Il2CppEventDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata properties; // Il2CppPropertyDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata methods; // Il2CppMethodDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata parameterDefaultValues; // Il2CppParameterDefaultValue

        [Version(Min = 38)]
        public Il2CppSectionMetadata fieldDefaultValues; // Il2CppFieldDefaultValue

        [Version(Min = 38)]
        public Il2CppSectionMetadata fieldAndParameterDefaultValueData; // uint8_t

        [Version(Min = 38)]
        public Il2CppSectionMetadata fieldMarshaledSizes; // Il2CppFieldMarshaledSize

        [Version(Min = 38)]
        public Il2CppSectionMetadata parameters; // Il2CppParameterDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata fields; // Il2CppFieldDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata genericParameters; // Il2CppGenericParameter

        [Version(Min = 38)]
        public Il2CppSectionMetadata genericParameterConstraints; // TypeIndex

        [Version(Min = 38)]
        public Il2CppSectionMetadata genericContainers; // Il2CppGenericContainer

        [Version(Min = 38)]
        public Il2CppSectionMetadata nestedTypes; // TypeDefinitionIndex

        [Version(Min = 38)]
        public Il2CppSectionMetadata interfaces; // TypeIndex

        [Version(Min = 38)]
        public Il2CppSectionMetadata vtableMethods; // EncodedMethodIndex

        [Version(Min = 38)]
        public Il2CppSectionMetadata interfaceOffsets; // Il2CppInterfaceOffsetPair

        [Version(Min = 38)]
        public Il2CppSectionMetadata typeDefinitions; // Il2CppTypeDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata images; // Il2CppImageDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata assemblies; // Il2CppAssemblyDefinition

        [Version(Min = 38)]
        public Il2CppSectionMetadata fieldRefs; // Il2CppFieldRef

        [Version(Min = 38)]
        public Il2CppSectionMetadata referencedAssemblies; // int32_t

        [Version(Min = 38)]
        public Il2CppSectionMetadata attributeData;

        [Version(Min = 38)]
        public Il2CppSectionMetadata attributeDataRanges;

        [Version(Min = 38)]
        public Il2CppSectionMetadata unresolvedIndirectCallParameterTypes; // TypeIndex

        [Version(Min = 38)]
        public Il2CppSectionMetadata unresolvedIndirectCallParameterRanges; // Il2CppMetadataRange

        [Version(Min = 38)]
        public Il2CppSectionMetadata windowsRuntimeTypeNames; // Il2CppWindowsRuntimeTypeNamePair

        [Version(Min = 38)]
        public Il2CppSectionMetadata windowsRuntimeStrings; // const char*

        [Version(Min = 38)]
        public Il2CppSectionMetadata exportedTypeDefinitions; // TypeDefinitionIndex
    }

    public class Il2CppAssemblyDefinition
    {
        public int imageIndex;

        [Version(Min = 24.1)]
        public uint token;

        [Version(Min = 38)]
        public uint moduleToken;

        [Version(Max = 24)]
        public int customAttributeIndex;

        [Version(Min = 20)]
        public int referencedAssemblyStart;

        [Version(Min = 20)]
        public int referencedAssemblyCount;

        public Il2CppAssemblyNameDefinition aname;
    }

    public class Il2CppAssemblyNameDefinition
    {
        public uint nameIndex;
        public uint cultureIndex;

        [Version(Max = 24.3)]
        public int hashValueIndex;

        public uint publicKeyIndex;
        public uint hash_alg;
        public int hash_len;
        public uint flags;
        public int major;
        public int minor;
        public int build;
        public int revision;

        [ArrayLength(Length = 8)]
        public byte[] public_key_token;
    }

    public class Il2CppImageDefinition
    {
        public uint nameIndex;
        public int assemblyIndex;

        public TypeDefinitionIndex typeStart;
        public uint typeCount;

        [Version(Min = 24)]
        public TypeDefinitionIndex exportedTypeStart;

        [Version(Min = 24)]
        public uint exportedTypeCount;

        public int entryPointIndex;

        [Version(Min = 19)]
        public uint token;

        [Version(Min = 24.1)]
        public int customAttributeStart;

        [Version(Min = 24.1)]
        public uint customAttributeCount;
    }

    public class Il2CppTypeDefinition
    {
        public uint nameIndex;
        public uint namespaceIndex;

        [Version(Max = 24)]
        public int customAttributeIndex;

        public TypeIndex byvalTypeIndex;

        [Version(Max = 24.5)]
        public int byrefTypeIndex;

        public TypeIndex declaringTypeIndex;
        public TypeIndex parentIndex;

        [Version(Max = 31)]
        public int elementTypeIndex; // we can probably remove this one. Only used for enums

        [Version(Max = 24.1)]
        public int rgctxStartIndex;

        [Version(Max = 24.1)]
        public int rgctxCount;

        public GenericContainerIndex genericContainerIndex;

        [Version(Max = 22)]
        public int delegateWrapperFromManagedToNativeIndex;

        [Version(Max = 22)]
        public int marshalingFunctionsIndex;

        [Version(Min = 21, Max = 22)]
        public int ccwFunctionIndex;

        [Version(Min = 21, Max = 22)]
        public int guidIndex;

        public uint flags;

        public int fieldStart;
        public int methodStart;
        public int eventStart;
        public int propertyStart;
        public int nestedTypesStart;
        public int interfacesStart;
        public int vtableStart;
        public int interfaceOffsetsStart;

        public ushort method_count;
        public ushort property_count;
        public ushort field_count;
        public ushort event_count;
        public ushort nested_type_count;
        public ushort vtable_count;
        public ushort interfaces_count;
        public ushort interface_offsets_count;

        // bitfield to portably encode boolean values as single bits
        // 01 - valuetype;
        // 02 - enumtype;
        // 03 - has_finalize;
        // 04 - has_cctor;
        // 05 - is_blittable;
        // 06 - is_import_or_windows_runtime;
        // 07-10 - One of nine possible PackingSize values (0, 1, 2, 4, 8, 16, 32, 64, or 128)
        // 11 - PackingSize is default
        // 12 - ClassSize is default
        // 13-16 - One of nine possible PackingSize values (0, 1, 2, 4, 8, 16, 32, 64, or 128) - the specified packing size (even for explicit layouts)
        public uint bitfield;

        [Version(Min = 19)]
        public uint token;

        public bool IsValueType => (bitfield & 0x1) == 1;
        public bool IsEnum => ((bitfield >> 1) & 0x1) == 1;

        public int GetEnumElementTypeIndex(double version)
        {
            // In versions < 35, elementTypeIndex exists
            // In versions >= 35, we use parentIndex instead
            var field = typeof(Il2CppTypeDefinition).GetField("elementTypeIndex");
            var versionAttributes = field.GetCustomAttributes<VersionAttribute>().ToArray();
            if (versionAttributes.Length <= 0)
            {
                return elementTypeIndex;
            }

            var versionAttribute = versionAttributes[0];

            if (versionAttribute.Min <= version && version <= versionAttribute.Max)
            {
                return elementTypeIndex;
            }

            // Field does not exist; return parentIndex instead
            return parentIndex;
        }
    }

    public class Il2CppMethodDefinition
    {
        public uint nameIndex;
        public TypeDefinitionIndex declaringType;
        public TypeIndex returnType;

        [Version(Min = 31)]
        public int returnParameterToken;

        public ParameterIndex parameterStart;

        [Version(Max = 24)]
        public int customAttributeIndex;

        public GenericContainerIndex genericContainerIndex;

        [Version(Max = 24.1)]
        public int methodIndex;

        [Version(Max = 24.1)]
        public int invokerIndex;

        [Version(Max = 24.1)]
        public int delegateWrapperIndex;

        [Version(Max = 24.1)]
        public int rgctxStartIndex;

        [Version(Max = 24.1)]
        public int rgctxCount;

        public uint token;
        public ushort flags;
        public ushort iflags;
        public ushort slot;
        public ushort parameterCount;

        public void Xor(int value)
        {
            nameIndex ^= 0x686u;
            declaringType.value ^= 0x686;
            returnType.value ^= 0x686;
            parameterStart.value ^= 0x686;
            genericContainerIndex.value ^= 0x686;
            token ^= 0x686;
            flags ^= 0x686;
            slot ^= 0x686;
        }
    }

    public class Il2CppParameterDefinition
    {
        public uint nameIndex;
        public uint token;

        [Version(Max = 24)]
        public int customAttributeIndex;

        public TypeIndex typeIndex;
    }

    public class Il2CppFieldDefinition
    {
        public uint nameIndex;
        public TypeIndex typeIndex;

        [Version(Max = 24)]
        public int customAttributeIndex;

        [Version(Min = 19)]
        public uint token;
    }

    public class Il2CppFieldDefaultValue
    {
        public int fieldIndex;
        public TypeIndex typeIndex;
        public int dataIndex;
    }

    public class Il2CppPropertyDefinition
    {
        public uint nameIndex;
        public int get;
        public int set;
        public uint attrs;

        [Version(Max = 24)]
        public int customAttributeIndex;

        [Version(Min = 19)]
        public uint token;

        public void Xor(int value)
        {
            nameIndex ^= 0x2479u;
            get ^= value;
            set ^= value;
            attrs ^= 0x2479u;
        }
    }

    public class Il2CppInterfaceOffsetPair
    {
        public TypeIndex interfaceTypeIndex;
        public int offset;
    }


    public class Il2CppCustomAttributeTypeRange
    {
        [Version(Min = 24.1)]
        public uint token;

        public int start;
        public int count;
    }

    public class Il2CppMetadataUsageList
    {
        public uint start;
        public uint count;
    }

    public class Il2CppMetadataUsagePair
    {
        public uint destinationIndex;
        public uint encodedSourceIndex;
    }

    public class Il2CppStringLiteral
    {
        [Version(Max = 31)]
        public uint length;

        public int dataIndex;

        public void Xor()
        {
            dataIndex ^= 0x1BF52;
            length ^= 0x1BF52u;
        }
    }

    public class Il2CppParameterDefaultValue
    {
        public ParameterIndex parameterIndex;
        public TypeIndex typeIndex;
        public int dataIndex;

        public void Xor(int i)
        {
            parameterIndex.value ^= i;
            typeIndex.value ^= i;
            dataIndex ^= i;
        }
    }

    public class Il2CppEventDefinition
    {
        public uint nameIndex;
        public TypeIndex typeIndex;
        public int add;
        public int remove;
        public int raise;

        [Version(Max = 24)]
        public int customAttributeIndex;

        [Version(Min = 19)]
        public uint token;

        // 异或
        public void Xor(int value)
        {
            nameIndex = (uint)(nameIndex ^ value);
            typeIndex.value ^= value;
            add ^= value;
            remove ^= value;
            raise ^= value;
        }
    }

    public class Il2CppGenericContainer
    {
        /* index of the generic type definition or the generic method definition corresponding to this container */
        public int ownerIndex; // either index into Il2CppClass metadata array or Il2CppMethodDefinition array

        public int type_argc;

        /* If true, we're a generic method, otherwise a generic type definition. */
        public int is_method;

        /* Our type parameters. */
        public int genericParameterStart;
    }

    public class Il2CppFieldRef
    {
        public TypeIndex typeIndex;
        public int fieldIndex; // local offset into type fields
    }

    public class Il2CppGenericParameter
    {
        public GenericContainerIndex ownerIndex; /* Type or method this parameter was defined in. */
        public uint nameIndex;
        public short constraintsStart;
        public short constraintsCount;
        public ushort num;
        public ushort flags;
    }

    public class Il2CppConstraintIndex
    {
        public TypeIndex index;
    }

    public enum Il2CppRGCTXDataType
    {
        IL2CPP_RGCTX_DATA_INVALID,
        IL2CPP_RGCTX_DATA_TYPE,
        IL2CPP_RGCTX_DATA_CLASS,
        IL2CPP_RGCTX_DATA_METHOD,
        IL2CPP_RGCTX_DATA_ARRAY,
        IL2CPP_RGCTX_DATA_CONSTRAINED,
    }

    public class Il2CppRGCTXDefinitionData
    {
        public int rgctxDataDummy;
        public int methodIndex => rgctxDataDummy;
        public int typeIndex => rgctxDataDummy;
    }

    public class Il2CppRGCTXDefinition
    {
        public Il2CppRGCTXDataType type => type_post29 == 0 ? (Il2CppRGCTXDataType)type_pre29 : (Il2CppRGCTXDataType)type_post29;

        [Version(Max = 27.1)]
        public int type_pre29;

        [Version(Min = 29)]
        public ulong type_post29;

        [Version(Max = 27.1)]
        public Il2CppRGCTXDefinitionData data;

        [Version(Min = 27.2)]
        public ulong _data;
    }

    public enum Il2CppMetadataUsage
    {
        kIl2CppMetadataUsageInvalid,
        kIl2CppMetadataUsageTypeInfo,
        kIl2CppMetadataUsageIl2CppType,
        kIl2CppMetadataUsageMethodDef,
        kIl2CppMetadataUsageFieldInfo,
        kIl2CppMetadataUsageStringLiteral,
        kIl2CppMetadataUsageMethodRef,
    };

    public class Il2CppCustomAttributeDataRange
    {
        public uint token;
        public uint startOffset;
    }

    // Types with custom deserialization rules
    public interface ICustomType
    {
    }

    public class TypeIndex : ICustomType
    {
        public int value;

        public TypeIndex(int value)
        {
            this.value = value;
        }

        public static implicit operator int(TypeIndex type)
        {
            return type.value;
        }
    }

    public class TypeDefinitionIndex : ICustomType
    {
        public int value;

        public TypeDefinitionIndex(int value)
        {
            this.value = value;
        }

        public static implicit operator int(TypeDefinitionIndex typeDef)
        {
            return typeDef.value;
        }
    }

    public class GenericContainerIndex : ICustomType
    {
        public int value;

        public GenericContainerIndex(int value)
        {
            this.value = value;
        }

        public static implicit operator int(GenericContainerIndex genericContainer)
        {
            return genericContainer.value;
        }
    }

    public class ParameterIndex : ICustomType
    {
        public int value;

        public ParameterIndex(int value)
        {
            this.value = value;
        }

        public static implicit operator int(ParameterIndex parameter)
        {
            return parameter.value;
        }
    }
}