export interface Speaker {
  name: string
  role: string
  company: string
  companyShort: string
  photo: string
  qr: string
  linkedin: string
}

const asset = (path: string) => `${import.meta.env.BASE_URL}${path}`

export const alberto: Speaker = {
  name: 'Alberto Mori',
  role: 'Software Developer',
  company: 'CodicePlastico',
  companyShort: 'CodicePlastico',
  photo: asset('images/alberto.jpg'),
  qr: asset('images/qr-alberto.svg'),
  linkedin: 'https://www.linkedin.com/in/morialberto/',
}

export const fabio: Speaker = {
  name: 'Fabio Spaziani',
  role: 'Software Developer',
  company: 'Ellycode',
  companyShort: 'Ellycode',
  photo: asset('images/fabio.jpg'),
  qr: asset('images/qr-fabio.svg'),
  linkedin: 'https://www.linkedin.com/in/fabio-spaz/',
}
