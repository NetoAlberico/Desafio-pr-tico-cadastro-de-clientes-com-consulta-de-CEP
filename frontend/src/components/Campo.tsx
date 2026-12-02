import type { InputHTMLAttributes, ReactNode, Ref } from 'react'

interface CampoProps extends InputHTMLAttributes<HTMLInputElement> {
  id: string
  rotulo: string
  erro?: string
  dica?: ReactNode
  opcional?: boolean
  ref?: Ref<HTMLInputElement>
  className?: string
}

/** Campo de formulário com rótulo, dica e mensagem de erro acessíveis. */
export function Campo({ id, rotulo, erro, dica, opcional, className, ref, ...input }: CampoProps) {
  const idErro = `${id}-erro`
  const idDica = `${id}-dica`
  const descritoPor = [erro ? idErro : null, dica ? idDica : null].filter(Boolean).join(' ') || undefined

  return (
    <div className={`campo ${erro ? 'campo--erro' : ''} ${className ?? ''}`}>
      <label htmlFor={id}>
        {rotulo}
        {opcional && <span className="campo__opcional"> (opcional)</span>}
      </label>
      <input
        id={id}
        name={id}
        ref={ref}
        aria-invalid={erro ? true : undefined}
        aria-describedby={descritoPor}
        {...input}
      />
      {dica && !erro && <p id={idDica} className="campo__dica">{dica}</p>}
      {erro && <p id={idErro} className="campo__erro">{erro}</p>}
    </div>
  )
}
