export interface Speaker {
  name: string
  role: string
  company: string
  companyShort: string
  photo: string
  qr: string
  linkedin: string
}

export const alberto: Speaker = {
  name: 'Alberto Mori',
  role: 'Software Developer',
  company: 'Codice Plastico',
  companyShort: 'Codice Plastico',
  photo: '/images/alberto.jpg',
  qr: '/images/qr-alberto.svg',
  linkedin: 'https://www.linkedin.com/in/morialberto/',
}

export const fabio: Speaker = {
  name: 'Fabio Spaziani',
  role: 'Software Developer',
  company: 'Ellycode',
  companyShort: 'Ellycode',
  photo: '/images/fabio.jpg',
  qr: '/images/qr-fabio.svg',
  linkedin: 'https://www.linkedin.com/in/fabio-spaz/',
}
