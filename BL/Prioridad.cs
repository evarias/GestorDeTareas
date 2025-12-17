using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Prioridad
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities()) { 
                
                    var query = (from prioridadDB in context.Prioridads
                                 select prioridadDB).ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var item in query)
                        {
                            ML.Prioridad prioridad = new ML.Prioridad();

                            prioridad.IdPrioridad = item.IdPrioridad;
                            prioridad.PrioridadDescripcion = item.Descripcion;

                            result.Objects.Add(prioridad);
                            result.Correct = true;
                        }
                       
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMesagge = ex.Message;
            }
            return result;
        }
    }
}
