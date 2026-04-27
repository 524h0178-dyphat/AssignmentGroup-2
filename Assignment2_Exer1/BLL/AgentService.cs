using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AgentService
    {
        private readonly AgentRepository _agentRepository;

        public AgentService()
        {
            _agentRepository = new AgentRepository();
        }

        public List<Agent> GetAllAgents()
        {
            return _agentRepository.GetAllAgents();
        }

        public Agent GetAgent(int id)
        {
            return _agentRepository.GetAgentById(id);
        }

        public void AddAgent(Agent agent)
        {
            // Business Logic: Bắt lỗi nếu tên đại lý bị bỏ trống
            if (string.IsNullOrWhiteSpace(agent.AgentName))
            {
                throw new Exception("Tên đại lý không được để trống.");
            }

            _agentRepository.AddAgent(agent);
        }

        public void UpdateAgent(Agent agent)
        {
            if (string.IsNullOrWhiteSpace(agent.AgentName))
            {
                throw new Exception("Tên đại lý không được để trống.");
            }

            _agentRepository.UpdateAgent(agent);
        }

        public void DeleteAgent(int id)
        {
            // Tùy chọn Business Logic: Có thể kiểm tra xem Agent này đã có Order nào chưa 
            // trước khi cho phép xóa để tránh lỗi khóa ngoại (Foreign Key constraint).

            _agentRepository.DeleteAgent(id);
        }
    }
}