using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AgentRepository
    {
        private readonly AssignmentDbContext _context;

        public AgentRepository()
        {
            _context = new AssignmentDbContext();
        }

        // Lấy danh sách tất cả đại lý
        public List<Agent> GetAllAgents()
        {
            return _context.Agents.ToList();
        }

        // Lấy thông tin 1 đại lý theo ID
        public Agent GetAgentById(int id)
        {
            return _context.Agents.FirstOrDefault(a => a.AgentID == id);
        }

        // Thêm đại lý mới
        public void AddAgent(Agent agent)
        {
            _context.Agents.Add(agent);
            _context.SaveChanges();
        }

        // Cập nhật thông tin đại lý
        public void UpdateAgent(Agent agent)
        {
            var existingAgent = _context.Agents.FirstOrDefault(a => a.AgentID == agent.AgentID);

            if (existingAgent != null)
            {
                existingAgent.AgentName = agent.AgentName;
                existingAgent.Address = agent.Address;

                _context.SaveChanges();
            }
        }

        // Xóa đại lý
        public void DeleteAgent(int id)
        {
            var agent = _context.Agents.FirstOrDefault(a => a.AgentID == id);

            if (agent != null)
            {
                _context.Agents.Remove(agent);
                _context.SaveChanges();
            }
        }
    }
}
