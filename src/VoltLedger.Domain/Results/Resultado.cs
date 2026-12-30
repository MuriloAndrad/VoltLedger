namespace VoltLedger.Domain.Results;

public class Resultado<T>
{
    public bool Sucesso {get;}

    public T? Valor {get;}

    public string? MensagemErro{get;}

    private Resultado(bool sucesso, T? valor, string? mensagem){
        Sucesso = sucesso;
        Valor = valor;
        MensagemErro = mensagem;
    }

    public static Resultado<T> Ok(T valor)
    {   
        return new Resultado<T>(true, valor, null);
    }

    public static Resultado<T> Falha(string mensagem)
    {
        return new Resultado<T>(false, default, mensagem);
    }

    
}