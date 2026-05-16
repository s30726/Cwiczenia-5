using ComputerManagerAPI.DTOs.Requests;
using ComputerManagerAPI.DTOs.Responses;

namespace ComputerManagerAPI.Services.Interfaces;

public interface IPcService
{
    Task<IEnumerable<PcResponseDto>> GetAllAsync();

    Task<IEnumerable<PcComponentsResponseDto>?> GetComponentsAsync(int pcId);

    Task<PcResponseDto> CreateAsync(CreatePcRequestDto dto);

    Task<bool> UpdateAsync(int id, UpdatePcRequestDto dto);

    Task<bool> DeleteAsync(int id);
}